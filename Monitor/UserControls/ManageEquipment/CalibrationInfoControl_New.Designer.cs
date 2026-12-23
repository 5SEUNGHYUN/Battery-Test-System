
namespace Monitor.UserControls.ManageEquipment
{
    partial class CalibrationInfoControl_New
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
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel26 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.cbCaliDataSel = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cbCaliState = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.lbCaliProcessCh = new System.Windows.Forms.Label();
            this.lbCaliProcess = new System.Windows.Forms.Label();
            this.lbCaliStatus = new System.Windows.Forms.Label();
            this.lbCaliStatus2 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnSetPoint = new System.Windows.Forms.Button();
            this.btnSetErrorRange = new System.Windows.Forms.Button();
            this.lbCaliMode = new System.Windows.Forms.Label();
            this.lbCaliMode2 = new System.Windows.Forms.Label();
            this.lbOperationJig2 = new System.Windows.Forms.Label();
            this.lbOperationJig = new System.Windows.Forms.Label();
            this.lbOperationTray2 = new System.Windows.Forms.Label();
            this.lbOperationTray = new System.Windows.Forms.Label();
            this.lbRTStepStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnApplyCali = new System.Windows.Forms.Button();
            this.btnNotApplyCali = new System.Windows.Forms.Button();
            this.btnCaliCsvSave = new System.Windows.Forms.Button();
            this.btnCaliCsvAllSave = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.togActiveCH = new BCCustomControls.BCControls.BCToggleButton();
            this.label16 = new System.Windows.Forms.Label();
            this.togMaintTrayUp = new BCCustomControls.BCControls.BCToggleButton();
            this.btnMoveStopping = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.lbBdCnt = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbChCnt = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvCaliData = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel26.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaliData)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel9.ColumnCount = 1;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.Controls.Add(this.tableLayoutPanel26, 0, 0);
            this.tableLayoutPanel9.Controls.Add(this.groupBox10, 0, 1);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 2;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(1600, 550);
            this.tableLayoutPanel9.TabIndex = 5;
            // 
            // tableLayoutPanel26
            // 
            this.tableLayoutPanel26.ColumnCount = 2;
            this.tableLayoutPanel26.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 270F));
            this.tableLayoutPanel26.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel26.Controls.Add(this.tableLayoutPanel5, 1, 0);
            this.tableLayoutPanel26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel26.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel26.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel26.Name = "tableLayoutPanel26";
            this.tableLayoutPanel26.RowCount = 1;
            this.tableLayoutPanel26.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel26.Size = new System.Drawing.Size(1600, 200);
            this.tableLayoutPanel26.TabIndex = 3;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.ColumnCount = 16;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel5.Controls.Add(this.btnOpenFolder, 12, 1);
            this.tableLayoutPanel5.Controls.Add(this.cbCaliDataSel, 2, 5);
            this.tableLayoutPanel5.Controls.Add(this.label13, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.label10, 12, 0);
            this.tableLayoutPanel5.Controls.Add(this.label9, 10, 0);
            this.tableLayoutPanel5.Controls.Add(this.cbCaliState, 4, 5);
            this.tableLayoutPanel5.Controls.Add(this.label12, 3, 5);
            this.tableLayoutPanel5.Controls.Add(this.lbCaliProcessCh, 3, 4);
            this.tableLayoutPanel5.Controls.Add(this.lbCaliProcess, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.lbCaliStatus, 2, 2);
            this.tableLayoutPanel5.Controls.Add(this.lbCaliStatus2, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnStart, 8, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnSetPoint, 6, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnSetErrorRange, 6, 1);
            this.tableLayoutPanel5.Controls.Add(this.lbCaliMode, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.lbCaliMode2, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationJig2, 3, 1);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationJig, 3, 2);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationTray2, 4, 1);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationTray, 4, 2);
            this.tableLayoutPanel5.Controls.Add(this.lbRTStepStatus, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.label1, 6, 0);
            this.tableLayoutPanel5.Controls.Add(this.label2, 8, 0);
            this.tableLayoutPanel5.Controls.Add(this.label7, 3, 3);
            this.tableLayoutPanel5.Controls.Add(this.label6, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.btnStop, 8, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnApplyCali, 10, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnNotApplyCali, 10, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnCaliCsvSave, 12, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnCaliCsvAllSave, 12, 3);
            this.tableLayoutPanel5.Controls.Add(this.label11, 14, 0);
            this.tableLayoutPanel5.Controls.Add(this.label15, 14, 1);
            this.tableLayoutPanel5.Controls.Add(this.togActiveCH, 14, 2);
            this.tableLayoutPanel5.Controls.Add(this.label16, 14, 3);
            this.tableLayoutPanel5.Controls.Add(this.togMaintTrayUp, 14, 4);
            this.tableLayoutPanel5.Controls.Add(this.btnMoveStopping, 14, 5);
            this.tableLayoutPanel5.Controls.Add(this.label4, 6, 4);
            this.tableLayoutPanel5.Controls.Add(this.lbBdCnt, 8, 4);
            this.tableLayoutPanel5.Controls.Add(this.label5, 6, 5);
            this.tableLayoutPanel5.Controls.Add(this.lbChCnt, 8, 5);
            this.tableLayoutPanel5.Controls.Add(this.btnClear, 10, 5);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(273, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 7;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(1324, 194);
            this.tableLayoutPanel5.TabIndex = 2;
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOpenFolder.Enabled = false;
            this.btnOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenFolder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOpenFolder.ForeColor = System.Drawing.Color.White;
            this.btnOpenFolder.Location = new System.Drawing.Point(1054, 34);
            this.btnOpenFolder.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(125, 28);
            this.btnOpenFolder.TabIndex = 69;
            this.btnOpenFolder.Text = "Open folder";
            this.btnOpenFolder.UseVisualStyleBackColor = false;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // cbCaliDataSel
            // 
            this.cbCaliDataSel.Dock = System.Windows.Forms.DockStyle.Left;
            this.cbCaliDataSel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCaliDataSel.Enabled = false;
            this.cbCaliDataSel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCaliDataSel.FormattingEnabled = true;
            this.cbCaliDataSel.Items.AddRange(new object[] {
            "Volt.",
            "Curr Charge.",
            "Curr Discharge."});
            this.cbCaliDataSel.Location = new System.Drawing.Point(168, 163);
            this.cbCaliDataSel.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cbCaliDataSel.Name = "cbCaliDataSel";
            this.cbCaliDataSel.Size = new System.Drawing.Size(125, 25);
            this.cbCaliDataSel.TabIndex = 3;
            this.cbCaliDataSel.SelectedIndexChanged += new System.EventHandler(this.cbCaliDataSel_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(8, 163);
            this.label13.Margin = new System.Windows.Forms.Padding(3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(154, 27);
            this.label13.TabIndex = 1;
            this.label13.Text = "Volt/Curr";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(1055, 3);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(123, 26);
            this.label10.TabIndex = 61;
            this.label10.Text = "File save(*.CSV)";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(921, 3);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(123, 26);
            this.label9.TabIndex = 60;
            this.label9.Text = "Apply";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbCaliState
            // 
            this.cbCaliState.Dock = System.Windows.Forms.DockStyle.Left;
            this.cbCaliState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCaliState.Enabled = false;
            this.cbCaliState.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCaliState.FormattingEnabled = true;
            this.cbCaliState.Items.AddRange(new object[] {
            "Before Cali",
            "After Cali"});
            this.cbCaliState.Location = new System.Drawing.Point(488, 163);
            this.cbCaliState.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cbCaliState.Name = "cbCaliState";
            this.cbCaliState.Size = new System.Drawing.Size(125, 25);
            this.cbCaliState.TabIndex = 2;
            this.cbCaliState.SelectedIndexChanged += new System.EventHandler(this.cbCaliDataSel_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(328, 163);
            this.label12.Margin = new System.Windows.Forms.Padding(3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(154, 27);
            this.label12.TabIndex = 0;
            this.label12.Text = "Before/After Calibration";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbCaliProcessCh
            // 
            this.lbCaliProcessCh.AutoSize = true;
            this.lbCaliProcessCh.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lbCaliProcessCh, 2);
            this.lbCaliProcessCh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliProcessCh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaliProcessCh.Location = new System.Drawing.Point(328, 128);
            this.lbCaliProcessCh.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliProcessCh.Name = "lbCaliProcessCh";
            this.lbCaliProcessCh.Size = new System.Drawing.Size(314, 29);
            this.lbCaliProcessCh.TabIndex = 59;
            this.lbCaliProcessCh.Text = "-";
            this.lbCaliProcessCh.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbCaliProcess
            // 
            this.lbCaliProcess.AutoSize = true;
            this.lbCaliProcess.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lbCaliProcess, 2);
            this.lbCaliProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliProcess.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaliProcess.Location = new System.Drawing.Point(8, 128);
            this.lbCaliProcess.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliProcess.Name = "lbCaliProcess";
            this.lbCaliProcess.Size = new System.Drawing.Size(314, 29);
            this.lbCaliProcess.TabIndex = 58;
            this.lbCaliProcess.Text = "-";
            this.lbCaliProcess.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbCaliStatus
            // 
            this.lbCaliStatus.AutoSize = true;
            this.lbCaliStatus.BackColor = System.Drawing.Color.Gray;
            this.lbCaliStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaliStatus.Location = new System.Drawing.Point(168, 64);
            this.lbCaliStatus.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliStatus.Name = "lbCaliStatus";
            this.lbCaliStatus.Size = new System.Drawing.Size(154, 29);
            this.lbCaliStatus.TabIndex = 26;
            this.lbCaliStatus.Text = "Disconnect";
            this.lbCaliStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbCaliStatus2
            // 
            this.lbCaliStatus2.AutoSize = true;
            this.lbCaliStatus2.BackColor = System.Drawing.Color.Gray;
            this.lbCaliStatus2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliStatus2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaliStatus2.Location = new System.Drawing.Point(168, 35);
            this.lbCaliStatus2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbCaliStatus2.Name = "lbCaliStatus2";
            this.lbCaliStatus2.Size = new System.Drawing.Size(154, 29);
            this.lbCaliStatus2.TabIndex = 25;
            this.lbCaliStatus2.Text = "Status";
            this.lbCaliStatus2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStart.Enabled = false;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(786, 34);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(125, 28);
            this.btnStart.TabIndex = 42;
            this.btnStart.Text = "Cali. Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnOperate_Click);
            // 
            // btnSetPoint
            // 
            this.btnSetPoint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSetPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSetPoint.Enabled = false;
            this.btnSetPoint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetPoint.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSetPoint.ForeColor = System.Drawing.Color.White;
            this.btnSetPoint.Location = new System.Drawing.Point(652, 66);
            this.btnSetPoint.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetPoint.Name = "btnSetPoint";
            this.btnSetPoint.Size = new System.Drawing.Size(125, 28);
            this.btnSetPoint.TabIndex = 41;
            this.btnSetPoint.Text = "Gap Range Set";
            this.btnSetPoint.UseVisualStyleBackColor = false;
            this.btnSetPoint.Click += new System.EventHandler(this.btnSetPoint_Click);
            // 
            // btnSetErrorRange
            // 
            this.btnSetErrorRange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSetErrorRange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSetErrorRange.Enabled = false;
            this.btnSetErrorRange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetErrorRange.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetErrorRange.ForeColor = System.Drawing.Color.White;
            this.btnSetErrorRange.Location = new System.Drawing.Point(652, 34);
            this.btnSetErrorRange.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetErrorRange.Name = "btnSetErrorRange";
            this.btnSetErrorRange.Size = new System.Drawing.Size(125, 28);
            this.btnSetErrorRange.TabIndex = 40;
            this.btnSetErrorRange.Text = "Error Range Setting";
            this.btnSetErrorRange.UseVisualStyleBackColor = false;
            this.btnSetErrorRange.Click += new System.EventHandler(this.btnSetErrorRange_Click);
            // 
            // lbCaliMode
            // 
            this.lbCaliMode.AutoSize = true;
            this.lbCaliMode.BackColor = System.Drawing.Color.Gray;
            this.lbCaliMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliMode.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaliMode.Location = new System.Drawing.Point(8, 64);
            this.lbCaliMode.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliMode.Name = "lbCaliMode";
            this.lbCaliMode.Size = new System.Drawing.Size(154, 29);
            this.lbCaliMode.TabIndex = 24;
            this.lbCaliMode.Text = "Manual";
            this.lbCaliMode.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbCaliMode2
            // 
            this.lbCaliMode2.AutoSize = true;
            this.lbCaliMode2.BackColor = System.Drawing.Color.Gray;
            this.lbCaliMode2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliMode2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCaliMode2.Location = new System.Drawing.Point(8, 35);
            this.lbCaliMode2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbCaliMode2.Name = "lbCaliMode2";
            this.lbCaliMode2.Size = new System.Drawing.Size(154, 29);
            this.lbCaliMode2.TabIndex = 23;
            this.lbCaliMode2.Text = "Mode";
            this.lbCaliMode2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbOperationJig2
            // 
            this.lbOperationJig2.AutoSize = true;
            this.lbOperationJig2.BackColor = System.Drawing.Color.White;
            this.lbOperationJig2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbOperationJig2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationJig2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationJig2.Location = new System.Drawing.Point(328, 35);
            this.lbOperationJig2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbOperationJig2.Name = "lbOperationJig2";
            this.lbOperationJig2.Size = new System.Drawing.Size(154, 29);
            this.lbOperationJig2.TabIndex = 27;
            this.lbOperationJig2.Text = "Jig State";
            this.lbOperationJig2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbOperationJig
            // 
            this.lbOperationJig.AutoSize = true;
            this.lbOperationJig.BackColor = System.Drawing.Color.White;
            this.lbOperationJig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationJig.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationJig.Location = new System.Drawing.Point(328, 64);
            this.lbOperationJig.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbOperationJig.Name = "lbOperationJig";
            this.lbOperationJig.Size = new System.Drawing.Size(154, 29);
            this.lbOperationJig.TabIndex = 28;
            this.lbOperationJig.Text = "Open";
            this.lbOperationJig.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbOperationTray2
            // 
            this.lbOperationTray2.AutoSize = true;
            this.lbOperationTray2.BackColor = System.Drawing.Color.White;
            this.lbOperationTray2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbOperationTray2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationTray2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationTray2.Location = new System.Drawing.Point(488, 35);
            this.lbOperationTray2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbOperationTray2.Name = "lbOperationTray2";
            this.lbOperationTray2.Size = new System.Drawing.Size(154, 29);
            this.lbOperationTray2.TabIndex = 29;
            this.lbOperationTray2.Text = "Tray In";
            this.lbOperationTray2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbOperationTray
            // 
            this.lbOperationTray.AutoSize = true;
            this.lbOperationTray.BackColor = System.Drawing.Color.White;
            this.lbOperationTray.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationTray.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationTray.Location = new System.Drawing.Point(488, 64);
            this.lbOperationTray.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbOperationTray.Name = "lbOperationTray";
            this.lbOperationTray.Size = new System.Drawing.Size(154, 29);
            this.lbOperationTray.TabIndex = 30;
            this.lbOperationTray.Text = "-";
            this.lbOperationTray.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbRTStepStatus
            // 
            this.lbRTStepStatus.AutoSize = true;
            this.tableLayoutPanel5.SetColumnSpan(this.lbRTStepStatus, 4);
            this.lbRTStepStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbRTStepStatus.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRTStepStatus.Location = new System.Drawing.Point(8, 3);
            this.lbRTStepStatus.Margin = new System.Windows.Forms.Padding(3);
            this.lbRTStepStatus.Name = "lbRTStepStatus";
            this.lbRTStepStatus.Size = new System.Drawing.Size(634, 26);
            this.lbRTStepStatus.TabIndex = 38;
            this.lbRTStepStatus.Text = "Stage Info";
            this.lbRTStepStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(653, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 26);
            this.label1.TabIndex = 39;
            this.label1.Text = "Setting";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(787, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 26);
            this.label2.TabIndex = 42;
            this.label2.Text = "Operate";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.label7, 2);
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(328, 99);
            this.label7.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(314, 29);
            this.label7.TabIndex = 57;
            this.label7.Text = "Cali. Process Channel";
            this.label7.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.label6, 2);
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(8, 99);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(314, 29);
            this.label6.TabIndex = 56;
            this.label6.Text = "Cali. Process";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStop.Enabled = false;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(786, 66);
            this.btnStop.Margin = new System.Windows.Forms.Padding(2);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(125, 28);
            this.btnStop.TabIndex = 43;
            this.btnStop.Text = "Cali. Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnOperate_Click);
            // 
            // btnApplyCali
            // 
            this.btnApplyCali.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnApplyCali.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnApplyCali.Enabled = false;
            this.btnApplyCali.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyCali.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnApplyCali.ForeColor = System.Drawing.Color.White;
            this.btnApplyCali.Location = new System.Drawing.Point(920, 34);
            this.btnApplyCali.Margin = new System.Windows.Forms.Padding(2);
            this.btnApplyCali.Name = "btnApplyCali";
            this.btnApplyCali.Size = new System.Drawing.Size(125, 28);
            this.btnApplyCali.TabIndex = 62;
            this.btnApplyCali.Text = "Apply Cali. Data";
            this.btnApplyCali.UseVisualStyleBackColor = false;
            this.btnApplyCali.Click += new System.EventHandler(this.btnCaliApply_Click);
            // 
            // btnNotApplyCali
            // 
            this.btnNotApplyCali.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnNotApplyCali.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNotApplyCali.Enabled = false;
            this.btnNotApplyCali.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotApplyCali.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnNotApplyCali.ForeColor = System.Drawing.Color.White;
            this.btnNotApplyCali.Location = new System.Drawing.Point(920, 66);
            this.btnNotApplyCali.Margin = new System.Windows.Forms.Padding(2);
            this.btnNotApplyCali.Name = "btnNotApplyCali";
            this.btnNotApplyCali.Size = new System.Drawing.Size(125, 28);
            this.btnNotApplyCali.TabIndex = 63;
            this.btnNotApplyCali.Text = "Not applied";
            this.btnNotApplyCali.UseVisualStyleBackColor = false;
            this.btnNotApplyCali.Click += new System.EventHandler(this.btnCaliApply_Click);
            // 
            // btnCaliCsvSave
            // 
            this.btnCaliCsvSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCaliCsvSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaliCsvSave.Enabled = false;
            this.btnCaliCsvSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaliCsvSave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCaliCsvSave.ForeColor = System.Drawing.Color.White;
            this.btnCaliCsvSave.Location = new System.Drawing.Point(1054, 66);
            this.btnCaliCsvSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnCaliCsvSave.Name = "btnCaliCsvSave";
            this.btnCaliCsvSave.Size = new System.Drawing.Size(125, 28);
            this.btnCaliCsvSave.TabIndex = 64;
            this.btnCaliCsvSave.Text = "Current Stage";
            this.btnCaliCsvSave.UseVisualStyleBackColor = false;
            this.btnCaliCsvSave.Click += new System.EventHandler(this.btnCaliCsvSave_Click);
            // 
            // btnCaliCsvAllSave
            // 
            this.btnCaliCsvAllSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCaliCsvAllSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaliCsvAllSave.Enabled = false;
            this.btnCaliCsvAllSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaliCsvAllSave.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCaliCsvAllSave.ForeColor = System.Drawing.Color.White;
            this.btnCaliCsvAllSave.Location = new System.Drawing.Point(1054, 98);
            this.btnCaliCsvAllSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnCaliCsvAllSave.Name = "btnCaliCsvAllSave";
            this.btnCaliCsvAllSave.Size = new System.Drawing.Size(125, 28);
            this.btnCaliCsvAllSave.TabIndex = 65;
            this.btnCaliCsvAllSave.Text = "All Stage";
            this.btnCaliCsvAllSave.UseVisualStyleBackColor = false;
            this.btnCaliCsvAllSave.Click += new System.EventHandler(this.btnCaliCsvSave_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(1189, 3);
            this.label11.Margin = new System.Windows.Forms.Padding(3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(123, 26);
            this.label11.TabIndex = 67;
            this.label11.Text = "OPTION";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(1189, 35);
            this.label15.Margin = new System.Windows.Forms.Padding(3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(123, 26);
            this.label15.TabIndex = 1;
            this.label15.Text = "Display the currently\r\nactive channel at the top";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label15.Visible = false;
            // 
            // togActiveCH
            // 
            this.togActiveCH.BackColor = System.Drawing.Color.White;
            this.togActiveCH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togActiveCH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togActiveCH.FbOffColor = System.Drawing.Color.Silver;
            this.togActiveCH.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togActiveCH.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togActiveCH.Location = new System.Drawing.Point(1216, 67);
            this.togActiveCH.Margin = new System.Windows.Forms.Padding(30, 3, 30, 3);
            this.togActiveCH.MinimumSize = new System.Drawing.Size(45, 22);
            this.togActiveCH.Name = "togActiveCH";
            this.togActiveCH.OffBackColor = System.Drawing.Color.Maroon;
            this.togActiveCH.OffText = "  Drive Disable";
            this.togActiveCH.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togActiveCH.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togActiveCH.OnText = "  Drive Enable";
            this.togActiveCH.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togActiveCH.Size = new System.Drawing.Size(69, 26);
            this.togActiveCH.TabIndex = 69;
            this.togActiveCH.ThinButton = false;
            this.togActiveCH.UseRound = true;
            this.togActiveCH.UseText = false;
            this.togActiveCH.UseVisualStyleBackColor = false;
            this.togActiveCH.Visible = false;
            this.togActiveCH.CheckedChanged += new System.EventHandler(this.togActiveCH_CheckedChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(1189, 99);
            this.label16.Margin = new System.Windows.Forms.Padding(3);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(123, 26);
            this.label16.TabIndex = 2;
            this.label16.Text = "Maintain the\r\nTray Up state";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label16.Visible = false;
            // 
            // togMaintTrayUp
            // 
            this.togMaintTrayUp.BackColor = System.Drawing.Color.White;
            this.togMaintTrayUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togMaintTrayUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togMaintTrayUp.FbOffColor = System.Drawing.Color.Silver;
            this.togMaintTrayUp.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togMaintTrayUp.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togMaintTrayUp.Location = new System.Drawing.Point(1216, 131);
            this.togMaintTrayUp.Margin = new System.Windows.Forms.Padding(30, 3, 30, 3);
            this.togMaintTrayUp.MinimumSize = new System.Drawing.Size(45, 22);
            this.togMaintTrayUp.Name = "togMaintTrayUp";
            this.togMaintTrayUp.OffBackColor = System.Drawing.Color.Maroon;
            this.togMaintTrayUp.OffText = "  Drive Disable";
            this.togMaintTrayUp.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togMaintTrayUp.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togMaintTrayUp.OnText = "  Drive Enable";
            this.togMaintTrayUp.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togMaintTrayUp.Size = new System.Drawing.Size(69, 26);
            this.togMaintTrayUp.TabIndex = 70;
            this.togMaintTrayUp.ThinButton = false;
            this.togMaintTrayUp.UseRound = true;
            this.togMaintTrayUp.UseText = false;
            this.togMaintTrayUp.UseVisualStyleBackColor = false;
            this.togMaintTrayUp.Visible = false;
            this.togMaintTrayUp.CheckedChanged += new System.EventHandler(this.togMaintTrayUp_CheckedChanged);
            // 
            // btnMoveStopping
            // 
            this.btnMoveStopping.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnMoveStopping.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoveStopping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoveStopping.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMoveStopping.ForeColor = System.Drawing.Color.White;
            this.btnMoveStopping.Location = new System.Drawing.Point(1188, 162);
            this.btnMoveStopping.Margin = new System.Windows.Forms.Padding(2);
            this.btnMoveStopping.Name = "btnMoveStopping";
            this.btnMoveStopping.Size = new System.Drawing.Size(125, 29);
            this.btnMoveStopping.TabIndex = 55;
            this.btnMoveStopping.Text = "Move to Stopping";
            this.btnMoveStopping.UseVisualStyleBackColor = false;
            this.btnMoveStopping.Visible = false;
            this.btnMoveStopping.Click += new System.EventHandler(this.btnJigOpen_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(653, 131);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 26);
            this.label4.TabIndex = 47;
            this.label4.Text = "Board count :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbBdCnt
            // 
            this.lbBdCnt.AutoSize = true;
            this.lbBdCnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbBdCnt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBdCnt.Location = new System.Drawing.Point(787, 131);
            this.lbBdCnt.Margin = new System.Windows.Forms.Padding(3);
            this.lbBdCnt.Name = "lbBdCnt";
            this.lbBdCnt.Size = new System.Drawing.Size(123, 26);
            this.lbBdCnt.TabIndex = 49;
            this.lbBdCnt.Text = "9";
            this.lbBdCnt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(653, 163);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 27);
            this.label5.TabIndex = 48;
            this.label5.Text = "Channel count :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbChCnt
            // 
            this.lbChCnt.AutoSize = true;
            this.lbChCnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbChCnt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbChCnt.Location = new System.Drawing.Point(787, 163);
            this.lbChCnt.Margin = new System.Windows.Forms.Padding(3);
            this.lbChCnt.Name = "lbChCnt";
            this.lbChCnt.Size = new System.Drawing.Size(123, 27);
            this.lbChCnt.TabIndex = 50;
            this.lbChCnt.Text = "72";
            this.lbChCnt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(920, 162);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(125, 29);
            this.btnClear.TabIndex = 55;
            this.btnClear.Text = "Data Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Visible = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.tableLayoutPanel12);
            this.groupBox10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox10.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox10.Location = new System.Drawing.Point(0, 200);
            this.groupBox10.Margin = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.groupBox10.Name = "groupBox10";
            this.groupBox10.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.groupBox10.Size = new System.Drawing.Size(1597, 350);
            this.groupBox10.TabIndex = 1;
            this.groupBox10.TabStop = false;
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 3;
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel12.Controls.Add(this.dgvCaliData, 0, 0);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel12.Location = new System.Drawing.Point(3, 19);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 2;
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel12.Size = new System.Drawing.Size(1591, 328);
            this.tableLayoutPanel12.TabIndex = 0;
            // 
            // dgvCaliData
            // 
            this.dgvCaliData.AllowUserToAddRows = false;
            this.dgvCaliData.AllowUserToDeleteRows = false;
            this.dgvCaliData.AllowUserToResizeColumns = false;
            this.dgvCaliData.AllowUserToResizeRows = false;
            this.dgvCaliData.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCaliData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCaliData.ColumnHeadersHeight = 45;
            this.dgvCaliData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCaliData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1});
            this.tableLayoutPanel12.SetColumnSpan(this.dgvCaliData, 3);
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCaliData.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCaliData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCaliData.Location = new System.Drawing.Point(2, 2);
            this.dgvCaliData.Margin = new System.Windows.Forms.Padding(2, 2, 2, 1);
            this.dgvCaliData.MultiSelect = false;
            this.dgvCaliData.Name = "dgvCaliData";
            this.dgvCaliData.ReadOnly = true;
            this.dgvCaliData.RowHeadersVisible = false;
            this.dgvCaliData.RowHeadersWidth = 51;
            this.dgvCaliData.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.tableLayoutPanel12.SetRowSpan(this.dgvCaliData, 2);
            this.dgvCaliData.RowTemplate.Height = 27;
            this.dgvCaliData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCaliData.Size = new System.Drawing.Size(1587, 325);
            this.dgvCaliData.TabIndex = 1;
            this.dgvCaliData.VirtualMode = true;
            this.dgvCaliData.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCaliData_CellFormatting);
            this.dgvCaliData.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvCaliData_CellPainting);
            this.dgvCaliData.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.dgvCaliData_CellValueNeeded);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Column1";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 150;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Column1";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 150;
            // 
            // timerRealData
            // 
            this.timerRealData.Interval = 200;
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // CalibrationInfoControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel9);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "CalibrationInfoControl_New";
            this.Size = new System.Drawing.Size(1600, 550);
            this.Load += new System.EventHandler(this.CalibrationInfoControl_Load);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel26.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.tableLayoutPanel12.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaliData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel26;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbCaliProcessCh;
        private System.Windows.Forms.Label lbCaliProcess;
        private System.Windows.Forms.Label lbCaliStatus;
        private System.Windows.Forms.Label lbCaliStatus2;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnSetPoint;
        private System.Windows.Forms.Button btnSetErrorRange;
        private System.Windows.Forms.Label lbCaliMode;
        private System.Windows.Forms.Label lbCaliMode2;
        private System.Windows.Forms.Label lbOperationJig2;
        private System.Windows.Forms.Label lbOperationJig;
        private System.Windows.Forms.Label lbOperationTray2;
        private System.Windows.Forms.Label lbOperationTray;
        private System.Windows.Forms.Label lbRTStepStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbBdCnt;
        private System.Windows.Forms.Label lbChCnt;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnApplyCali;
        private System.Windows.Forms.Button btnNotApplyCali;
        private System.Windows.Forms.Button btnCaliCsvSave;
        private System.Windows.Forms.Button btnCaliCsvAllSave;
        public BCCustomControls.BCControls.BCToggleButton togMaintTrayUp;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        public BCCustomControls.BCControls.BCToggleButton togActiveCH;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbCaliState;
        private System.Windows.Forms.ComboBox cbCaliDataSel;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;
        private System.Windows.Forms.DataGridView dgvCaliData;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btnMoveStopping;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Timer timerRealData;
    }
}
