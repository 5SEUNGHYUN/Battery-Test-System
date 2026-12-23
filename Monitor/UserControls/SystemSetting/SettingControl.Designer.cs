
namespace Monitor.UserControls
{
    partial class SettingControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvChamberStatus = new System.Windows.Forms.DataGridView();
            this.gvEnable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.gvBayFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gvStation = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.gvSBC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gvPLC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gvConnect = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.cbHVBdFWVersion = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.lbFanBdFWVersion = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lbTempBdFWVersion = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.nbFwUploadTimeout = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.btnUserConfigEdit = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nbIPCCount = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnMasterBoardReboot = new System.Windows.Forms.Button();
            this.btnFWUpload = new System.Windows.Forms.Button();
            this.btnChannelBoardReboot = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.nbRunCmdTimeout = new System.Windows.Forms.NumericUpDown();
            this.btnChFWUpload = new System.Windows.Forms.Button();
            this.btnMasBdFWVersion = new System.Windows.Forms.Button();
            this.lbMasBdFWVersion = new System.Windows.Forms.Label();
            this.cbChBdFWVersion = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.rbCh = new System.Windows.Forms.RadioButton();
            this.rbTemp = new System.Windows.Forms.RadioButton();
            this.rbFan = new System.Windows.Forms.RadioButton();
            this.rbHV = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.cbChmodel = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.cbLogPeriod = new System.Windows.Forms.ComboBox();
            this.label29 = new System.Windows.Forms.Label();
            this.cbChartDBUse = new System.Windows.Forms.CheckBox();
            this.label28 = new System.Windows.Forms.Label();
            this.cbIdleRun = new System.Windows.Forms.CheckBox();
            this.cbPLCConEn = new System.Windows.Forms.CheckBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.cbMESMode = new System.Windows.Forms.ComboBox();
            this.btnFMSSet = new System.Windows.Forms.Button();
            this.btnVacuSetting = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.cbMaintVacuUseEnable = new System.Windows.Forms.CheckBox();
            this.label17 = new System.Windows.Forms.Label();
            this.cbHVVoltCheck = new System.Windows.Forms.CheckBox();
            this.label23 = new System.Windows.Forms.Label();
            this.cbCalibrationSch = new System.Windows.Forms.ComboBox();
            this.cbHVAlarmEnable = new System.Windows.Forms.CheckBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cbMonitoringEnable = new System.Windows.Forms.CheckBox();
            this.tbMonitorBrokerIP = new System.Windows.Forms.TextBox();
            this.cbInterlockCheck = new System.Windows.Forms.CheckBox();
            this.labelInterLockCheck = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.cbSBCConEn = new System.Windows.Forms.CheckBox();
            this.cbPowerEfficiencyLog = new System.Windows.Forms.CheckBox();
            this.label24 = new System.Windows.Forms.Label();
            this.cbChartSamplingEnable = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbHistoryLogLevel = new System.Windows.Forms.ComboBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.cbBay = new System.Windows.Forms.ComboBox();
            this.cbFloor = new System.Windows.Forms.ComboBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.btnUserBayFloorSet = new System.Windows.Forms.Button();
            this.timerIPCStatus = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewComboBoxColumn1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label31 = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChamberStatus)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nbFwUploadTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbIPCCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRunCmdTimeout)).BeginInit();
            this.tableLayoutPanel6.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.28572F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.92256F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.84175F));
            this.tableLayoutPanel1.Controls.Add(this.btnSave, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.657658F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.34234F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1485, 536);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(3, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(443, 35);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox1.Location = new System.Drawing.Point(3, 44);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(443, 489);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SBC Setting && Select";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.dgvChamberStatus, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(437, 465);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // dgvChamberStatus
            // 
            this.dgvChamberStatus.AllowUserToAddRows = false;
            this.dgvChamberStatus.AllowUserToDeleteRows = false;
            this.dgvChamberStatus.AllowUserToResizeColumns = false;
            this.dgvChamberStatus.AllowUserToResizeRows = false;
            this.dgvChamberStatus.BackgroundColor = System.Drawing.Color.White;
            this.dgvChamberStatus.ColumnHeadersHeight = 29;
            this.dgvChamberStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChamberStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gvEnable,
            this.gvBayFloor,
            this.gvStation,
            this.gvSBC,
            this.gvPLC,
            this.gvConnect});
            this.tableLayoutPanel2.SetColumnSpan(this.dgvChamberStatus, 4);
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvChamberStatus.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgvChamberStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChamberStatus.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvChamberStatus.Location = new System.Drawing.Point(3, 3);
            this.dgvChamberStatus.MultiSelect = false;
            this.dgvChamberStatus.Name = "dgvChamberStatus";
            this.dgvChamberStatus.RowHeadersVisible = false;
            this.dgvChamberStatus.RowHeadersWidth = 51;
            this.dgvChamberStatus.RowTemplate.Height = 27;
            this.dgvChamberStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChamberStatus.Size = new System.Drawing.Size(431, 459);
            this.dgvChamberStatus.TabIndex = 1;
            this.dgvChamberStatus.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridView1_RowsAdded);
            this.dgvChamberStatus.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dataGridView1_RowsRemoved);
            // 
            // gvEnable
            // 
            this.gvEnable.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.gvEnable.HeaderText = "Enable";
            this.gvEnable.MinimumWidth = 8;
            this.gvEnable.Name = "gvEnable";
            this.gvEnable.Width = 56;
            // 
            // gvBayFloor
            // 
            this.gvBayFloor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.gvBayFloor.HeaderText = "Bay-Floor";
            this.gvBayFloor.MinimumWidth = 6;
            this.gvBayFloor.Name = "gvBayFloor";
            this.gvBayFloor.ReadOnly = true;
            this.gvBayFloor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gvBayFloor.Width = 75;
            // 
            // gvStation
            // 
            this.gvStation.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.gvStation.HeaderText = "Station";
            this.gvStation.Items.AddRange(new object[] {
            "Formation"});
            this.gvStation.MinimumWidth = 8;
            this.gvStation.Name = "gvStation";
            this.gvStation.Width = 60;
            // 
            // gvSBC
            // 
            this.gvSBC.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.gvSBC.HeaderText = "SBC IP";
            this.gvSBC.MinimumWidth = 6;
            this.gvSBC.Name = "gvSBC";
            this.gvSBC.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // gvPLC
            // 
            this.gvPLC.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.gvPLC.HeaderText = "PLC IP";
            this.gvPLC.MinimumWidth = 8;
            this.gvPLC.Name = "gvPLC";
            this.gvPLC.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gvPLC.Visible = false;
            // 
            // gvConnect
            // 
            this.gvConnect.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.gvConnect.HeaderText = "Connect";
            this.gvConnect.MinimumWidth = 8;
            this.gvConnect.Name = "gvConnect";
            this.gvConnect.ReadOnly = true;
            this.gvConnect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(452, 44);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(571, 489);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Info";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel1.Controls.Add(this.tableLayoutPanel4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(565, 465);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 4;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.39926F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.32091F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.72737F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 7.552469F));
            this.tableLayoutPanel4.Controls.Add(this.cbHVBdFWVersion, 1, 8);
            this.tableLayoutPanel4.Controls.Add(this.label15, 0, 8);
            this.tableLayoutPanel4.Controls.Add(this.lbFanBdFWVersion, 1, 12);
            this.tableLayoutPanel4.Controls.Add(this.label11, 0, 12);
            this.tableLayoutPanel4.Controls.Add(this.lbTempBdFWVersion, 1, 7);
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 7);
            this.tableLayoutPanel4.Controls.Add(this.label9, 0, 9);
            this.tableLayoutPanel4.Controls.Add(this.label8, 0, 5);
            this.tableLayoutPanel4.Controls.Add(this.nbFwUploadTimeout, 1, 10);
            this.tableLayoutPanel4.Controls.Add(this.label7, 0, 10);
            this.tableLayoutPanel4.Controls.Add(this.btnUserConfigEdit, 1, 11);
            this.tableLayoutPanel4.Controls.Add(this.label3, 0, 11);
            this.tableLayoutPanel4.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.nbIPCCount, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.label5, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.btnMasterBoardReboot, 2, 2);
            this.tableLayoutPanel4.Controls.Add(this.btnFWUpload, 1, 2);
            this.tableLayoutPanel4.Controls.Add(this.btnChannelBoardReboot, 2, 4);
            this.tableLayoutPanel4.Controls.Add(this.label6, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.nbRunCmdTimeout, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.btnChFWUpload, 1, 4);
            this.tableLayoutPanel4.Controls.Add(this.btnMasBdFWVersion, 1, 5);
            this.tableLayoutPanel4.Controls.Add(this.lbMasBdFWVersion, 1, 6);
            this.tableLayoutPanel4.Controls.Add(this.cbChBdFWVersion, 1, 9);
            this.tableLayoutPanel4.Controls.Add(this.tableLayoutPanel6, 1, 3);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 14;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(565, 404);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // cbHVBdFWVersion
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.cbHVBdFWVersion, 3);
            this.cbHVBdFWVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbHVBdFWVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHVBdFWVersion.FormattingEnabled = true;
            this.cbHVBdFWVersion.Location = new System.Drawing.Point(178, 241);
            this.cbHVBdFWVersion.Margin = new System.Windows.Forms.Padding(1);
            this.cbHVBdFWVersion.Name = "cbHVBdFWVersion";
            this.cbHVBdFWVersion.Size = new System.Drawing.Size(386, 25);
            this.cbHVBdFWVersion.TabIndex = 23;
            // 
            // label15
            // 
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(1, 241);
            this.label15.Margin = new System.Windows.Forms.Padding(1);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(175, 28);
            this.label15.TabIndex = 22;
            this.label15.Text = "HV Board Version :";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbFanBdFWVersion
            // 
            this.lbFanBdFWVersion.AutoSize = true;
            this.lbFanBdFWVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel4.SetColumnSpan(this.lbFanBdFWVersion, 3);
            this.lbFanBdFWVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbFanBdFWVersion.Location = new System.Drawing.Point(178, 361);
            this.lbFanBdFWVersion.Margin = new System.Windows.Forms.Padding(1);
            this.lbFanBdFWVersion.Name = "lbFanBdFWVersion";
            this.lbFanBdFWVersion.Size = new System.Drawing.Size(386, 28);
            this.lbFanBdFWVersion.TabIndex = 21;
            this.lbFanBdFWVersion.Text = "Fan board fw version";
            this.lbFanBdFWVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbFanBdFWVersion.Visible = false;
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(1, 361);
            this.label11.Margin = new System.Windows.Forms.Padding(1);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(175, 28);
            this.label11.TabIndex = 20;
            this.label11.Text = "Fan Board Version :";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label11.Visible = false;
            // 
            // lbTempBdFWVersion
            // 
            this.lbTempBdFWVersion.AutoSize = true;
            this.lbTempBdFWVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel4.SetColumnSpan(this.lbTempBdFWVersion, 3);
            this.lbTempBdFWVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbTempBdFWVersion.Location = new System.Drawing.Point(178, 211);
            this.lbTempBdFWVersion.Margin = new System.Windows.Forms.Padding(1);
            this.lbTempBdFWVersion.Name = "lbTempBdFWVersion";
            this.lbTempBdFWVersion.Size = new System.Drawing.Size(386, 28);
            this.lbTempBdFWVersion.TabIndex = 19;
            this.lbTempBdFWVersion.Text = "Temp board fw version(Board1 / Board2 / Board3 / Board4)";
            this.lbTempBdFWVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(1, 211);
            this.label2.Margin = new System.Windows.Forms.Padding(1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(175, 28);
            this.label2.TabIndex = 18;
            this.label2.Text = "Temp Board Version :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(1, 271);
            this.label9.Margin = new System.Windows.Forms.Padding(1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(175, 28);
            this.label9.TabIndex = 15;
            this.label9.Text = "Channel Board Version :";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(1, 151);
            this.label8.Margin = new System.Windows.Forms.Padding(1);
            this.label8.Name = "label8";
            this.tableLayoutPanel4.SetRowSpan(this.label8, 2);
            this.label8.Size = new System.Drawing.Size(175, 58);
            this.label8.TabIndex = 14;
            this.label8.Text = "SBC  Version :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nbFwUploadTimeout
            // 
            this.nbFwUploadTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbFwUploadTimeout.Location = new System.Drawing.Point(178, 301);
            this.nbFwUploadTimeout.Margin = new System.Windows.Forms.Padding(1);
            this.nbFwUploadTimeout.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.nbFwUploadTimeout.Name = "nbFwUploadTimeout";
            this.nbFwUploadTimeout.Size = new System.Drawing.Size(158, 25);
            this.nbFwUploadTimeout.TabIndex = 9;
            this.nbFwUploadTimeout.Value = new decimal(new int[] {
            110,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(1, 301);
            this.label7.Margin = new System.Windows.Forms.Padding(1);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(175, 28);
            this.label7.TabIndex = 8;
            this.label7.Text = "FW Upload Timeout(sec) :";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label7.DoubleClick += new System.EventHandler(this.label7_DoubleClick);
            // 
            // btnUserConfigEdit
            // 
            this.btnUserConfigEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnUserConfigEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUserConfigEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserConfigEdit.ForeColor = System.Drawing.Color.White;
            this.btnUserConfigEdit.Location = new System.Drawing.Point(178, 331);
            this.btnUserConfigEdit.Margin = new System.Windows.Forms.Padding(1);
            this.btnUserConfigEdit.Name = "btnUserConfigEdit";
            this.btnUserConfigEdit.Size = new System.Drawing.Size(158, 28);
            this.btnUserConfigEdit.TabIndex = 6;
            this.btnUserConfigEdit.Text = "Edit";
            this.btnUserConfigEdit.UseVisualStyleBackColor = false;
            this.btnUserConfigEdit.Visible = false;
            this.btnUserConfigEdit.Click += new System.EventHandler(this.btnUserConfigEdit_Click);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(1, 331);
            this.label3.Margin = new System.Windows.Forms.Padding(1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 28);
            this.label3.TabIndex = 5;
            this.label3.Text = "UserConfig :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label3.Visible = false;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(1, 1);
            this.label1.Margin = new System.Windows.Forms.Padding(1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Chamber Count :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nbIPCCount
            // 
            this.nbIPCCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbIPCCount.Enabled = false;
            this.nbIPCCount.Location = new System.Drawing.Point(178, 1);
            this.nbIPCCount.Margin = new System.Windows.Forms.Padding(1);
            this.nbIPCCount.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.nbIPCCount.Name = "nbIPCCount";
            this.nbIPCCount.Size = new System.Drawing.Size(158, 25);
            this.nbIPCCount.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(1, 61);
            this.label4.Margin = new System.Windows.Forms.Padding(1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(175, 28);
            this.label4.TabIndex = 0;
            this.label4.Text = "SBC :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(1, 91);
            this.label5.Margin = new System.Windows.Forms.Padding(1);
            this.label5.Name = "label5";
            this.tableLayoutPanel4.SetRowSpan(this.label5, 2);
            this.label5.Size = new System.Drawing.Size(175, 58);
            this.label5.TabIndex = 0;
            this.label5.Text = "Channel/Temp/Fan/HV\r\nBoard :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnMasterBoardReboot
            // 
            this.btnMasterBoardReboot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnMasterBoardReboot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMasterBoardReboot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasterBoardReboot.ForeColor = System.Drawing.Color.White;
            this.btnMasterBoardReboot.Location = new System.Drawing.Point(338, 61);
            this.btnMasterBoardReboot.Margin = new System.Windows.Forms.Padding(1);
            this.btnMasterBoardReboot.Name = "btnMasterBoardReboot";
            this.btnMasterBoardReboot.Size = new System.Drawing.Size(182, 28);
            this.btnMasterBoardReboot.TabIndex = 4;
            this.btnMasterBoardReboot.Text = "Reboot";
            this.btnMasterBoardReboot.UseVisualStyleBackColor = false;
            this.btnMasterBoardReboot.Click += new System.EventHandler(this.btnMasterBoardReboot_Click);
            // 
            // btnFWUpload
            // 
            this.btnFWUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFWUpload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFWUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFWUpload.ForeColor = System.Drawing.Color.White;
            this.btnFWUpload.Location = new System.Drawing.Point(178, 61);
            this.btnFWUpload.Margin = new System.Windows.Forms.Padding(1);
            this.btnFWUpload.Name = "btnFWUpload";
            this.btnFWUpload.Size = new System.Drawing.Size(158, 28);
            this.btnFWUpload.TabIndex = 4;
            this.btnFWUpload.Text = "FW Upload";
            this.btnFWUpload.UseVisualStyleBackColor = false;
            this.btnFWUpload.Click += new System.EventHandler(this.btnFWUpload_Click);
            // 
            // btnChannelBoardReboot
            // 
            this.btnChannelBoardReboot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnChannelBoardReboot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnChannelBoardReboot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChannelBoardReboot.ForeColor = System.Drawing.Color.White;
            this.btnChannelBoardReboot.Location = new System.Drawing.Point(338, 121);
            this.btnChannelBoardReboot.Margin = new System.Windows.Forms.Padding(1);
            this.btnChannelBoardReboot.Name = "btnChannelBoardReboot";
            this.btnChannelBoardReboot.Size = new System.Drawing.Size(182, 28);
            this.btnChannelBoardReboot.TabIndex = 4;
            this.btnChannelBoardReboot.Text = "Ch B\'d Reboot";
            this.btnChannelBoardReboot.UseVisualStyleBackColor = false;
            this.btnChannelBoardReboot.Click += new System.EventHandler(this.btnChannelBoardReboot_Click);
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(1, 31);
            this.label6.Margin = new System.Windows.Forms.Padding(1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 28);
            this.label6.TabIndex = 0;
            this.label6.Text = "Run Cmd Timeout(ms):";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nbRunCmdTimeout
            // 
            this.nbRunCmdTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbRunCmdTimeout.Location = new System.Drawing.Point(178, 31);
            this.nbRunCmdTimeout.Margin = new System.Windows.Forms.Padding(1);
            this.nbRunCmdTimeout.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nbRunCmdTimeout.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nbRunCmdTimeout.Name = "nbRunCmdTimeout";
            this.nbRunCmdTimeout.Size = new System.Drawing.Size(158, 25);
            this.nbRunCmdTimeout.TabIndex = 1;
            this.nbRunCmdTimeout.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // btnChFWUpload
            // 
            this.btnChFWUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnChFWUpload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnChFWUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChFWUpload.ForeColor = System.Drawing.Color.White;
            this.btnChFWUpload.Location = new System.Drawing.Point(178, 121);
            this.btnChFWUpload.Margin = new System.Windows.Forms.Padding(1);
            this.btnChFWUpload.Name = "btnChFWUpload";
            this.btnChFWUpload.Size = new System.Drawing.Size(158, 28);
            this.btnChFWUpload.TabIndex = 7;
            this.btnChFWUpload.Text = "FW Upload";
            this.btnChFWUpload.UseVisualStyleBackColor = false;
            this.btnChFWUpload.Click += new System.EventHandler(this.btnChFWUpload_Click);
            // 
            // btnMasBdFWVersion
            // 
            this.btnMasBdFWVersion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnMasBdFWVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMasBdFWVersion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMasBdFWVersion.ForeColor = System.Drawing.Color.White;
            this.btnMasBdFWVersion.Location = new System.Drawing.Point(178, 151);
            this.btnMasBdFWVersion.Margin = new System.Windows.Forms.Padding(1);
            this.btnMasBdFWVersion.Name = "btnMasBdFWVersion";
            this.btnMasBdFWVersion.Size = new System.Drawing.Size(158, 28);
            this.btnMasBdFWVersion.TabIndex = 11;
            this.btnMasBdFWVersion.Text = "Version REQ";
            this.btnMasBdFWVersion.UseVisualStyleBackColor = false;
            this.btnMasBdFWVersion.Click += new System.EventHandler(this.Version_Request);
            // 
            // lbMasBdFWVersion
            // 
            this.lbMasBdFWVersion.AutoSize = true;
            this.lbMasBdFWVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel4.SetColumnSpan(this.lbMasBdFWVersion, 3);
            this.lbMasBdFWVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbMasBdFWVersion.Location = new System.Drawing.Point(178, 181);
            this.lbMasBdFWVersion.Margin = new System.Windows.Forms.Padding(1);
            this.lbMasBdFWVersion.Name = "lbMasBdFWVersion";
            this.lbMasBdFWVersion.Size = new System.Drawing.Size(386, 28);
            this.lbMasBdFWVersion.TabIndex = 13;
            this.lbMasBdFWVersion.Text = "SBC fw version";
            this.lbMasBdFWVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbChBdFWVersion
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.cbChBdFWVersion, 3);
            this.cbChBdFWVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbChBdFWVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChBdFWVersion.FormattingEnabled = true;
            this.cbChBdFWVersion.Location = new System.Drawing.Point(178, 271);
            this.cbChBdFWVersion.Margin = new System.Windows.Forms.Padding(1);
            this.cbChBdFWVersion.Name = "cbChBdFWVersion";
            this.cbChBdFWVersion.Size = new System.Drawing.Size(386, 25);
            this.cbChBdFWVersion.TabIndex = 16;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 4;
            this.tableLayoutPanel4.SetColumnSpan(this.tableLayoutPanel6, 3);
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel6.Controls.Add(this.rbCh, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.rbTemp, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.rbFan, 3, 0);
            this.tableLayoutPanel6.Controls.Add(this.rbHV, 2, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(177, 90);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(388, 30);
            this.tableLayoutPanel6.TabIndex = 17;
            // 
            // rbCh
            // 
            this.rbCh.Checked = true;
            this.rbCh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbCh.Location = new System.Drawing.Point(1, 1);
            this.rbCh.Margin = new System.Windows.Forms.Padding(1);
            this.rbCh.Name = "rbCh";
            this.rbCh.Size = new System.Drawing.Size(95, 28);
            this.rbCh.TabIndex = 0;
            this.rbCh.TabStop = true;
            this.rbCh.Text = "Channel";
            this.rbCh.UseVisualStyleBackColor = true;
            // 
            // rbTemp
            // 
            this.rbTemp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbTemp.Location = new System.Drawing.Point(98, 1);
            this.rbTemp.Margin = new System.Windows.Forms.Padding(1);
            this.rbTemp.Name = "rbTemp";
            this.rbTemp.Size = new System.Drawing.Size(95, 28);
            this.rbTemp.TabIndex = 1;
            this.rbTemp.Text = "Temp";
            this.rbTemp.UseVisualStyleBackColor = true;
            // 
            // rbFan
            // 
            this.rbFan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbFan.Location = new System.Drawing.Point(292, 1);
            this.rbFan.Margin = new System.Windows.Forms.Padding(1);
            this.rbFan.Name = "rbFan";
            this.rbFan.Size = new System.Drawing.Size(95, 28);
            this.rbFan.TabIndex = 2;
            this.rbFan.Text = "Fan";
            this.rbFan.UseVisualStyleBackColor = true;
            this.rbFan.Visible = false;
            // 
            // rbHV
            // 
            this.rbHV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbHV.Location = new System.Drawing.Point(195, 1);
            this.rbHV.Margin = new System.Windows.Forms.Padding(1);
            this.rbHV.Name = "rbHV";
            this.rbHV.Size = new System.Drawing.Size(95, 28);
            this.rbHV.TabIndex = 3;
            this.rbHV.Text = "HV";
            this.rbHV.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.panel2);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(1029, 44);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(453, 489);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Setting";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.Controls.Add(this.tableLayoutPanel5);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(447, 465);
            this.panel2.TabIndex = 0;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.AutoSize = true;
            this.tableLayoutPanel5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.46773F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.76226F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.77001F));
            this.tableLayoutPanel5.Controls.Add(this.cbChmodel, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.label13, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.label22, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.cbLogPeriod, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.label29, 0, 21);
            this.tableLayoutPanel5.Controls.Add(this.cbChartDBUse, 1, 21);
            this.tableLayoutPanel5.Controls.Add(this.label28, 0, 20);
            this.tableLayoutPanel5.Controls.Add(this.cbIdleRun, 1, 20);
            this.tableLayoutPanel5.Controls.Add(this.cbPLCConEn, 1, 19);
            this.tableLayoutPanel5.Controls.Add(this.label16, 0, 19);
            this.tableLayoutPanel5.Controls.Add(this.label14, 0, 18);
            this.tableLayoutPanel5.Controls.Add(this.cbMESMode, 1, 18);
            this.tableLayoutPanel5.Controls.Add(this.btnFMSSet, 2, 18);
            this.tableLayoutPanel5.Controls.Add(this.btnVacuSetting, 1, 17);
            this.tableLayoutPanel5.Controls.Add(this.label12, 0, 17);
            this.tableLayoutPanel5.Controls.Add(this.label21, 0, 16);
            this.tableLayoutPanel5.Controls.Add(this.cbMaintVacuUseEnable, 1, 16);
            this.tableLayoutPanel5.Controls.Add(this.label17, 0, 15);
            this.tableLayoutPanel5.Controls.Add(this.cbHVVoltCheck, 1, 15);
            this.tableLayoutPanel5.Controls.Add(this.label23, 0, 14);
            this.tableLayoutPanel5.Controls.Add(this.cbCalibrationSch, 1, 14);
            this.tableLayoutPanel5.Controls.Add(this.cbHVAlarmEnable, 1, 13);
            this.tableLayoutPanel5.Controls.Add(this.label20, 0, 13);
            this.tableLayoutPanel5.Controls.Add(this.label18, 0, 12);
            this.tableLayoutPanel5.Controls.Add(this.cbMonitoringEnable, 1, 12);
            this.tableLayoutPanel5.Controls.Add(this.tbMonitorBrokerIP, 2, 12);
            this.tableLayoutPanel5.Controls.Add(this.cbInterlockCheck, 1, 11);
            this.tableLayoutPanel5.Controls.Add(this.labelInterLockCheck, 0, 11);
            this.tableLayoutPanel5.Controls.Add(this.label19, 0, 10);
            this.tableLayoutPanel5.Controls.Add(this.cbSBCConEn, 1, 10);
            this.tableLayoutPanel5.Controls.Add(this.cbPowerEfficiencyLog, 1, 9);
            this.tableLayoutPanel5.Controls.Add(this.label24, 0, 9);
            this.tableLayoutPanel5.Controls.Add(this.cbChartSamplingEnable, 1, 8);
            this.tableLayoutPanel5.Controls.Add(this.label10, 0, 8);
            this.tableLayoutPanel5.Controls.Add(this.cbHistoryLogLevel, 1, 7);
            this.tableLayoutPanel5.Controls.Add(this.label26, 0, 7);
            this.tableLayoutPanel5.Controls.Add(this.label30, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.checkBox1, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.label31, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.checkBox2, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.label32, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.label33, 0, 5);
            this.tableLayoutPanel5.Controls.Add(this.label34, 0, 6);
            this.tableLayoutPanel5.Controls.Add(this.checkBox3, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.checkBox4, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.checkBox5, 1, 6);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(1);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 22;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(447, 465);
            this.tableLayoutPanel5.TabIndex = 1;
            // 
            // cbChmodel
            // 
            this.cbChmodel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbChmodel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChmodel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChmodel.FormattingEnabled = true;
            this.cbChmodel.Items.AddRange(new object[] {
            "ECP1010(80A)",
            "ECP1020(120A)"});
            this.cbChmodel.Location = new System.Drawing.Point(217, 31);
            this.cbChmodel.Margin = new System.Windows.Forms.Padding(1);
            this.cbChmodel.Name = "cbChmodel";
            this.cbChmodel.Size = new System.Drawing.Size(108, 25);
            this.cbChmodel.TabIndex = 37;
            // 
            // label13
            // 
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(1, 31);
            this.label13.Margin = new System.Windows.Forms.Padding(1);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(214, 28);
            this.label13.TabIndex = 36;
            this.label13.Text = "Channel Bd Model :";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label22
            // 
            this.label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label22.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(1, 1);
            this.label22.Margin = new System.Windows.Forms.Padding(1);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(214, 28);
            this.label22.TabIndex = 56;
            this.label22.Text = "Log Deletion Schedule :";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbLogPeriod
            // 
            this.cbLogPeriod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbLogPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLogPeriod.FormattingEnabled = true;
            this.cbLogPeriod.Items.AddRange(new object[] {
            "Indefinite",
            "Weekly",
            "Monthly",
            "Annually"});
            this.cbLogPeriod.Location = new System.Drawing.Point(217, 1);
            this.cbLogPeriod.Margin = new System.Windows.Forms.Padding(1);
            this.cbLogPeriod.Name = "cbLogPeriod";
            this.cbLogPeriod.Size = new System.Drawing.Size(108, 25);
            this.cbLogPeriod.TabIndex = 57;
            // 
            // label29
            // 
            this.label29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label29.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(1, 631);
            this.label29.Margin = new System.Windows.Forms.Padding(1);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(206, 28);
            this.label29.TabIndex = 66;
            this.label29.Text = "Chart Database Use : ";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label29.Visible = false;
            // 
            // cbChartDBUse
            // 
            this.cbChartDBUse.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbChartDBUse.Location = new System.Drawing.Point(217, 631);
            this.cbChartDBUse.Margin = new System.Windows.Forms.Padding(1);
            this.cbChartDBUse.Name = "cbChartDBUse";
            this.cbChartDBUse.Size = new System.Drawing.Size(104, 28);
            this.cbChartDBUse.TabIndex = 67;
            this.cbChartDBUse.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbChartDBUse.UseVisualStyleBackColor = true;
            this.cbChartDBUse.Visible = false;
            // 
            // label28
            // 
            this.label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label28.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(1, 601);
            this.label28.Margin = new System.Windows.Forms.Padding(1);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(206, 28);
            this.label28.TabIndex = 64;
            this.label28.Text = "Idle Run : ";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label28.Visible = false;
            // 
            // cbIdleRun
            // 
            this.cbIdleRun.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbIdleRun.Location = new System.Drawing.Point(217, 601);
            this.cbIdleRun.Margin = new System.Windows.Forms.Padding(1);
            this.cbIdleRun.Name = "cbIdleRun";
            this.cbIdleRun.Size = new System.Drawing.Size(104, 28);
            this.cbIdleRun.TabIndex = 65;
            this.cbIdleRun.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbIdleRun.UseVisualStyleBackColor = true;
            this.cbIdleRun.Visible = false;
            this.cbIdleRun.CheckedChanged += new System.EventHandler(this.cbIdelRun_CheckedChanged);
            // 
            // cbPLCConEn
            // 
            this.cbPLCConEn.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbPLCConEn.Checked = true;
            this.cbPLCConEn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbPLCConEn.Location = new System.Drawing.Point(217, 571);
            this.cbPLCConEn.Margin = new System.Windows.Forms.Padding(1);
            this.cbPLCConEn.Name = "cbPLCConEn";
            this.cbPLCConEn.Size = new System.Drawing.Size(104, 28);
            this.cbPLCConEn.TabIndex = 43;
            this.cbPLCConEn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbPLCConEn.UseVisualStyleBackColor = true;
            this.cbPLCConEn.Visible = false;
            // 
            // label16
            // 
            this.label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label16.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(1, 571);
            this.label16.Margin = new System.Windows.Forms.Padding(1);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(206, 28);
            this.label16.TabIndex = 42;
            this.label16.Text = "PLC Connect Enable(Test) :";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label16.Visible = false;
            // 
            // label14
            // 
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(1, 541);
            this.label14.Margin = new System.Windows.Forms.Padding(1);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(206, 28);
            this.label14.TabIndex = 34;
            this.label14.Text = "MES Mode / FMS Set :";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label14.Visible = false;
            // 
            // cbMESMode
            // 
            this.cbMESMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMESMode.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMESMode.FormattingEnabled = true;
            this.cbMESMode.Items.AddRange(new object[] {
            "Manual",
            "Auto"});
            this.cbMESMode.Location = new System.Drawing.Point(217, 541);
            this.cbMESMode.Margin = new System.Windows.Forms.Padding(1);
            this.cbMESMode.Name = "cbMESMode";
            this.cbMESMode.Size = new System.Drawing.Size(104, 25);
            this.cbMESMode.TabIndex = 35;
            this.cbMESMode.Visible = false;
            // 
            // btnFMSSet
            // 
            this.btnFMSSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFMSSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFMSSet.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFMSSet.ForeColor = System.Drawing.Color.White;
            this.btnFMSSet.Location = new System.Drawing.Point(327, 541);
            this.btnFMSSet.Margin = new System.Windows.Forms.Padding(1);
            this.btnFMSSet.Name = "btnFMSSet";
            this.btnFMSSet.Size = new System.Drawing.Size(114, 28);
            this.btnFMSSet.TabIndex = 38;
            this.btnFMSSet.Text = "Settings";
            this.btnFMSSet.UseVisualStyleBackColor = false;
            this.btnFMSSet.Visible = false;
            this.btnFMSSet.Click += new System.EventHandler(this.btnFMSSet_Click);
            // 
            // btnVacuSetting
            // 
            this.btnVacuSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.tableLayoutPanel5.SetColumnSpan(this.btnVacuSetting, 2);
            this.btnVacuSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVacuSetting.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVacuSetting.ForeColor = System.Drawing.Color.White;
            this.btnVacuSetting.Location = new System.Drawing.Point(217, 511);
            this.btnVacuSetting.Margin = new System.Windows.Forms.Padding(1);
            this.btnVacuSetting.Name = "btnVacuSetting";
            this.btnVacuSetting.Size = new System.Drawing.Size(220, 28);
            this.btnVacuSetting.TabIndex = 51;
            this.btnVacuSetting.Text = "Vacuum Setting";
            this.btnVacuSetting.UseVisualStyleBackColor = false;
            this.btnVacuSetting.Visible = false;
            this.btnVacuSetting.Click += new System.EventHandler(this.btnVacuSetting_Click);
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(1, 511);
            this.label12.Margin = new System.Windows.Forms.Padding(1);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(206, 28);
            this.label12.TabIndex = 24;
            this.label12.Text = "Vacuum Setting :";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label12.Visible = false;
            // 
            // label21
            // 
            this.label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label21.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(1, 481);
            this.label21.Margin = new System.Windows.Forms.Padding(1);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(206, 28);
            this.label21.TabIndex = 54;
            this.label21.Text = "Maint Vacuum Use Enable XX :";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label21.Visible = false;
            // 
            // cbMaintVacuUseEnable
            // 
            this.cbMaintVacuUseEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbMaintVacuUseEnable.Location = new System.Drawing.Point(217, 481);
            this.cbMaintVacuUseEnable.Margin = new System.Windows.Forms.Padding(1);
            this.cbMaintVacuUseEnable.Name = "cbMaintVacuUseEnable";
            this.cbMaintVacuUseEnable.Size = new System.Drawing.Size(104, 28);
            this.cbMaintVacuUseEnable.TabIndex = 55;
            this.cbMaintVacuUseEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbMaintVacuUseEnable.UseVisualStyleBackColor = true;
            this.cbMaintVacuUseEnable.Visible = false;
            // 
            // label17
            // 
            this.label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label17.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(1, 451);
            this.label17.Margin = new System.Windows.Forms.Padding(1);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(206, 28);
            this.label17.TabIndex = 44;
            this.label17.Text = "HV Status Check Enable :";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label17.Visible = false;
            // 
            // cbHVVoltCheck
            // 
            this.cbHVVoltCheck.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbHVVoltCheck.Location = new System.Drawing.Point(217, 451);
            this.cbHVVoltCheck.Margin = new System.Windows.Forms.Padding(1);
            this.cbHVVoltCheck.Name = "cbHVVoltCheck";
            this.cbHVVoltCheck.Size = new System.Drawing.Size(104, 28);
            this.cbHVVoltCheck.TabIndex = 45;
            this.cbHVVoltCheck.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbHVVoltCheck.UseVisualStyleBackColor = true;
            this.cbHVVoltCheck.Visible = false;
            // 
            // label23
            // 
            this.label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label23.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(1, 421);
            this.label23.Margin = new System.Windows.Forms.Padding(1);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(206, 28);
            this.label23.TabIndex = 58;
            this.label23.Text = "Calibration Schedule(month) :";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label23.Visible = false;
            // 
            // cbCalibrationSch
            // 
            this.cbCalibrationSch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCalibrationSch.FormattingEnabled = true;
            this.cbCalibrationSch.Location = new System.Drawing.Point(217, 421);
            this.cbCalibrationSch.Margin = new System.Windows.Forms.Padding(1);
            this.cbCalibrationSch.Name = "cbCalibrationSch";
            this.cbCalibrationSch.Size = new System.Drawing.Size(104, 25);
            this.cbCalibrationSch.TabIndex = 59;
            this.cbCalibrationSch.Visible = false;
            // 
            // cbHVAlarmEnable
            // 
            this.cbHVAlarmEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbHVAlarmEnable.Location = new System.Drawing.Point(217, 391);
            this.cbHVAlarmEnable.Margin = new System.Windows.Forms.Padding(1);
            this.cbHVAlarmEnable.Name = "cbHVAlarmEnable";
            this.cbHVAlarmEnable.Size = new System.Drawing.Size(104, 28);
            this.cbHVAlarmEnable.TabIndex = 53;
            this.cbHVAlarmEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbHVAlarmEnable.UseVisualStyleBackColor = true;
            this.cbHVAlarmEnable.Visible = false;
            // 
            // label20
            // 
            this.label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label20.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(1, 391);
            this.label20.Margin = new System.Windows.Forms.Padding(1);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(206, 28);
            this.label20.TabIndex = 52;
            this.label20.Text = "HV Alarm Enable(Test) XX :";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label20.Visible = false;
            // 
            // label18
            // 
            this.label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label18.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(1, 361);
            this.label18.Margin = new System.Windows.Forms.Padding(1);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(206, 28);
            this.label18.TabIndex = 46;
            this.label18.Text = "Sub Monitoring Enable/IP :";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label18.Visible = false;
            // 
            // cbMonitoringEnable
            // 
            this.cbMonitoringEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbMonitoringEnable.Location = new System.Drawing.Point(217, 361);
            this.cbMonitoringEnable.Margin = new System.Windows.Forms.Padding(1);
            this.cbMonitoringEnable.Name = "cbMonitoringEnable";
            this.cbMonitoringEnable.Size = new System.Drawing.Size(104, 28);
            this.cbMonitoringEnable.TabIndex = 47;
            this.cbMonitoringEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbMonitoringEnable.UseVisualStyleBackColor = true;
            this.cbMonitoringEnable.Visible = false;
            this.cbMonitoringEnable.CheckedChanged += new System.EventHandler(this.cbMonitoringEnable_CheckedChanged);
            // 
            // tbMonitorBrokerIP
            // 
            this.tbMonitorBrokerIP.Enabled = false;
            this.tbMonitorBrokerIP.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMonitorBrokerIP.Location = new System.Drawing.Point(327, 361);
            this.tbMonitorBrokerIP.Margin = new System.Windows.Forms.Padding(1);
            this.tbMonitorBrokerIP.Name = "tbMonitorBrokerIP";
            this.tbMonitorBrokerIP.Size = new System.Drawing.Size(114, 25);
            this.tbMonitorBrokerIP.TabIndex = 48;
            this.tbMonitorBrokerIP.Text = "192.168.1.100";
            this.tbMonitorBrokerIP.Visible = false;
            // 
            // cbInterlockCheck
            // 
            this.cbInterlockCheck.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbInterlockCheck.Location = new System.Drawing.Point(217, 331);
            this.cbInterlockCheck.Margin = new System.Windows.Forms.Padding(1);
            this.cbInterlockCheck.Name = "cbInterlockCheck";
            this.cbInterlockCheck.Size = new System.Drawing.Size(104, 28);
            this.cbInterlockCheck.TabIndex = 55;
            this.cbInterlockCheck.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbInterlockCheck.UseVisualStyleBackColor = true;
            this.cbInterlockCheck.Visible = false;
            // 
            // labelInterLockCheck
            // 
            this.labelInterLockCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelInterLockCheck.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInterLockCheck.Location = new System.Drawing.Point(1, 331);
            this.labelInterLockCheck.Margin = new System.Windows.Forms.Padding(1);
            this.labelInterLockCheck.Name = "labelInterLockCheck";
            this.labelInterLockCheck.Size = new System.Drawing.Size(206, 28);
            this.labelInterLockCheck.TabIndex = 63;
            this.labelInterLockCheck.Text = "InterLock Check : ";
            this.labelInterLockCheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.labelInterLockCheck.Visible = false;
            // 
            // label19
            // 
            this.label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label19.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(1, 301);
            this.label19.Margin = new System.Windows.Forms.Padding(1);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(206, 28);
            this.label19.TabIndex = 49;
            this.label19.Text = "SBC Connect Enable(Test) :";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label19.Visible = false;
            // 
            // cbSBCConEn
            // 
            this.cbSBCConEn.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbSBCConEn.Checked = true;
            this.cbSBCConEn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbSBCConEn.Location = new System.Drawing.Point(217, 301);
            this.cbSBCConEn.Margin = new System.Windows.Forms.Padding(1);
            this.cbSBCConEn.Name = "cbSBCConEn";
            this.cbSBCConEn.Size = new System.Drawing.Size(104, 28);
            this.cbSBCConEn.TabIndex = 50;
            this.cbSBCConEn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbSBCConEn.UseVisualStyleBackColor = true;
            this.cbSBCConEn.Visible = false;
            // 
            // cbPowerEfficiencyLog
            // 
            this.cbPowerEfficiencyLog.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbPowerEfficiencyLog.Location = new System.Drawing.Point(217, 271);
            this.cbPowerEfficiencyLog.Margin = new System.Windows.Forms.Padding(1);
            this.cbPowerEfficiencyLog.Name = "cbPowerEfficiencyLog";
            this.cbPowerEfficiencyLog.Size = new System.Drawing.Size(104, 28);
            this.cbPowerEfficiencyLog.TabIndex = 55;
            this.cbPowerEfficiencyLog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbPowerEfficiencyLog.UseVisualStyleBackColor = true;
            this.cbPowerEfficiencyLog.Visible = false;
            // 
            // label24
            // 
            this.label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label24.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(1, 271);
            this.label24.Margin = new System.Windows.Forms.Padding(1);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(206, 28);
            this.label24.TabIndex = 63;
            this.label24.Text = "Power Efficiency Logging : ";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label24.Visible = false;
            // 
            // cbChartSamplingEnable
            // 
            this.cbChartSamplingEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbChartSamplingEnable.Checked = true;
            this.cbChartSamplingEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbChartSamplingEnable.Location = new System.Drawing.Point(217, 241);
            this.cbChartSamplingEnable.Margin = new System.Windows.Forms.Padding(1);
            this.cbChartSamplingEnable.Name = "cbChartSamplingEnable";
            this.cbChartSamplingEnable.Size = new System.Drawing.Size(104, 28);
            this.cbChartSamplingEnable.TabIndex = 41;
            this.cbChartSamplingEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbChartSamplingEnable.UseVisualStyleBackColor = true;
            this.cbChartSamplingEnable.Visible = false;
            // 
            // label10
            // 
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(1, 241);
            this.label10.Margin = new System.Windows.Forms.Padding(1);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(206, 28);
            this.label10.TabIndex = 40;
            this.label10.Text = "Chart Sampling Algorithm XX :";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label10.Visible = false;
            // 
            // cbHistoryLogLevel
            // 
            this.cbHistoryLogLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHistoryLogLevel.FormattingEnabled = true;
            this.cbHistoryLogLevel.Items.AddRange(new object[] {
            "HIGH",
            "MIDDLE",
            "LOW"});
            this.cbHistoryLogLevel.Location = new System.Drawing.Point(217, 211);
            this.cbHistoryLogLevel.Margin = new System.Windows.Forms.Padding(1);
            this.cbHistoryLogLevel.Name = "cbHistoryLogLevel";
            this.cbHistoryLogLevel.Size = new System.Drawing.Size(104, 25);
            this.cbHistoryLogLevel.TabIndex = 61;
            this.cbHistoryLogLevel.Visible = false;
            // 
            // label26
            // 
            this.label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label26.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(1, 211);
            this.label26.Margin = new System.Windows.Forms.Padding(1);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(206, 28);
            this.label26.TabIndex = 63;
            this.label26.Text = "History Log Show Level :";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label26.Visible = false;
            // 
            // label30
            // 
            this.label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label30.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label30.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(1, 61);
            this.label30.Margin = new System.Windows.Forms.Padding(1);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(214, 28);
            this.label30.TabIndex = 40;
            this.label30.Text = "추가1 :";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label30.Visible = false;
            // 
            // checkBox1
            // 
            this.checkBox1.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox1.Location = new System.Drawing.Point(217, 61);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(1);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(108, 28);
            this.checkBox1.TabIndex = 41;
            this.checkBox1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 5;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.cbBay, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.cbFloor, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.label25, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label27, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnUserBayFloorSet, 4, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(452, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(571, 35);
            this.tableLayoutPanel3.TabIndex = 6;
            // 
            // cbBay
            // 
            this.cbBay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbBay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBay.FormattingEnabled = true;
            this.cbBay.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cbBay.Location = new System.Drawing.Point(83, 3);
            this.cbBay.Name = "cbBay";
            this.cbBay.Size = new System.Drawing.Size(74, 25);
            this.cbBay.TabIndex = 0;
            this.cbBay.Visible = false;
            // 
            // cbFloor
            // 
            this.cbFloor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbFloor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFloor.FormattingEnabled = true;
            this.cbFloor.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.cbFloor.Location = new System.Drawing.Point(243, 3);
            this.cbFloor.Name = "cbFloor";
            this.cbFloor.Size = new System.Drawing.Size(74, 25);
            this.cbFloor.TabIndex = 0;
            this.cbFloor.Visible = false;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label25.Location = new System.Drawing.Point(3, 3);
            this.label25.Margin = new System.Windows.Forms.Padding(3);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(74, 29);
            this.label25.TabIndex = 1;
            this.label25.Text = "Bay";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label25.Visible = false;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label27.Location = new System.Drawing.Point(163, 3);
            this.label27.Margin = new System.Windows.Forms.Padding(3);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(74, 29);
            this.label27.TabIndex = 1;
            this.label27.Text = "Floor";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label27.Visible = false;
            // 
            // btnUserBayFloorSet
            // 
            this.btnUserBayFloorSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUserBayFloorSet.Location = new System.Drawing.Point(323, 3);
            this.btnUserBayFloorSet.Name = "btnUserBayFloorSet";
            this.btnUserBayFloorSet.Size = new System.Drawing.Size(245, 29);
            this.btnUserBayFloorSet.TabIndex = 2;
            this.btnUserBayFloorSet.Text = "Manual(Bay && Floor) Set";
            this.btnUserBayFloorSet.UseVisualStyleBackColor = true;
            this.btnUserBayFloorSet.Visible = false;
            this.btnUserBayFloorSet.Click += new System.EventHandler(this.btnUserBayFloorSet_Click);
            // 
            // timerIPCStatus
            // 
            this.timerIPCStatus.Interval = 1000;
            this.timerIPCStatus.Tick += new System.EventHandler(this.timerIPCStatus_Tick);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewCheckBoxColumn1.HeaderText = "SSL";
            this.dataGridViewCheckBoxColumn1.MinimumWidth = 6;
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
            this.dataGridViewTextBoxColumn1.HeaderText = "Bay-Floor";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "SBC IP";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.HeaderText = "PLC IP";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle12;
            this.dataGridViewTextBoxColumn4.FillWeight = 50F;
            this.dataGridViewTextBoxColumn4.HeaderText = "SBC";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewComboBoxColumn1
            // 
            this.dataGridViewComboBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewComboBoxColumn1.HeaderText = "Tower";
            this.dataGridViewComboBoxColumn1.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.dataGridViewComboBoxColumn1.MinimumWidth = 8;
            this.dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            this.dataGridViewComboBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // dataGridViewComboBoxColumn2
            // 
            this.dataGridViewComboBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewComboBoxColumn2.HeaderText = "Level";
            this.dataGridViewComboBoxColumn2.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.dataGridViewComboBoxColumn2.MinimumWidth = 8;
            this.dataGridViewComboBoxColumn2.Name = "dataGridViewComboBoxColumn2";
            this.dataGridViewComboBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.FillWeight = 96F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Connect";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn6.FillWeight = 84F;
            this.dataGridViewTextBoxColumn6.HeaderText = "State";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label31
            // 
            this.label31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label31.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.Location = new System.Drawing.Point(1, 91);
            this.label31.Margin = new System.Windows.Forms.Padding(1);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(214, 28);
            this.label31.TabIndex = 40;
            this.label31.Text = "추가2 :";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label31.Visible = false;
            // 
            // checkBox2
            // 
            this.checkBox2.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox2.Location = new System.Drawing.Point(217, 91);
            this.checkBox2.Margin = new System.Windows.Forms.Padding(1);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(108, 28);
            this.checkBox2.TabIndex = 41;
            this.checkBox2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.Visible = false;
            // 
            // label32
            // 
            this.label32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label32.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(1, 121);
            this.label32.Margin = new System.Windows.Forms.Padding(1);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(214, 28);
            this.label32.TabIndex = 40;
            this.label32.Text = "추가3 :";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label32.Visible = false;
            // 
            // label33
            // 
            this.label33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label33.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label33.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(1, 151);
            this.label33.Margin = new System.Windows.Forms.Padding(1);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(214, 28);
            this.label33.TabIndex = 40;
            this.label33.Text = "추가4 :";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label33.Visible = false;
            // 
            // label34
            // 
            this.label34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label34.Font = new System.Drawing.Font("Segoe UI Semibold", 5.75F, System.Drawing.FontStyle.Bold);
            this.label34.Location = new System.Drawing.Point(1, 181);
            this.label34.Margin = new System.Windows.Forms.Padding(1);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(206, 28);
            this.label34.TabIndex = 40;
            this.label34.Text = "아래의 항목들을 숨기기 위해 판넬 5번을 fill로 변경함";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label34.Visible = false;
            // 
            // checkBox3
            // 
            this.checkBox3.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox3.Location = new System.Drawing.Point(217, 121);
            this.checkBox3.Margin = new System.Windows.Forms.Padding(1);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(108, 28);
            this.checkBox3.TabIndex = 41;
            this.checkBox3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.Visible = false;
            // 
            // checkBox4
            // 
            this.checkBox4.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox4.Location = new System.Drawing.Point(217, 151);
            this.checkBox4.Margin = new System.Windows.Forms.Padding(1);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(104, 28);
            this.checkBox4.TabIndex = 41;
            this.checkBox4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.Visible = false;
            // 
            // checkBox5
            // 
            this.checkBox5.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkBox5.Location = new System.Drawing.Point(217, 181);
            this.checkBox5.Margin = new System.Windows.Forms.Padding(1);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(108, 28);
            this.checkBox5.TabIndex = 41;
            this.checkBox5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.Visible = false;
            // 
            // SettingControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "SettingControl";
            this.Size = new System.Drawing.Size(1485, 536);
            this.Load += new System.EventHandler(this.SettingControl_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChamberStatus)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nbFwUploadTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbIPCCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbRunCmdTimeout)).EndInit();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvChamberStatus;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nbIPCCount;
        private System.Windows.Forms.Button btnMasterBoardReboot;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnChannelBoardReboot;
        private System.Windows.Forms.Button btnFWUpload;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nbRunCmdTimeout;
        private System.Windows.Forms.Button btnUserConfigEdit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnChFWUpload;
        private System.Windows.Forms.NumericUpDown nbFwUploadTimeout;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnMasBdFWVersion;
        private System.Windows.Forms.Label lbMasBdFWVersion;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbChBdFWVersion;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.RadioButton rbCh;
        private System.Windows.Forms.RadioButton rbTemp;
        private System.Windows.Forms.RadioButton rbFan;
        private System.Windows.Forms.RadioButton rbHV;
        private System.Windows.Forms.Label lbTempBdFWVersion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbMESMode;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbChmodel;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnFMSSet;
        private System.Windows.Forms.ComboBox cbHVBdFWVersion;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox cbChartSamplingEnable;
        private System.Windows.Forms.Timer timerIPCStatus;
        private System.Windows.Forms.CheckBox cbPLCConEn;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.CheckBox cbHVVoltCheck;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.CheckBox cbMonitoringEnable;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox tbMonitorBrokerIP;
        private System.Windows.Forms.CheckBox cbSBCConEn;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btnVacuSetting;
        private System.Windows.Forms.CheckBox cbHVAlarmEnable;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.CheckBox cbMaintVacuUseEnable;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ComboBox cbLogPeriod;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cbCalibrationSch;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.ComboBox cbHistoryLogLevel;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label lbFanBdFWVersion;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.CheckBox cbPowerEfficiencyLog;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.ComboBox cbBay;
        private System.Windows.Forms.ComboBox cbFloor;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Button btnUserBayFloorSet;
        private System.Windows.Forms.Label labelInterLockCheck;
        private System.Windows.Forms.CheckBox cbInterlockCheck;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.CheckBox cbIdleRun;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.CheckBox cbChartDBUse;
        private System.Windows.Forms.DataGridViewCheckBoxColumn gvEnable;
        private System.Windows.Forms.DataGridViewTextBoxColumn gvBayFloor;
        private System.Windows.Forms.DataGridViewComboBoxColumn gvStation;
        private System.Windows.Forms.DataGridViewTextBoxColumn gvSBC;
        private System.Windows.Forms.DataGridViewTextBoxColumn gvPLC;
        private System.Windows.Forms.DataGridViewTextBoxColumn gvConnect;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox5;
    }
}
