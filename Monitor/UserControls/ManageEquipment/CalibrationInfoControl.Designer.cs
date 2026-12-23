
namespace Monitor.UserControls
{
    partial class CalibrationInfoControl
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
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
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
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbBdCnt = new System.Windows.Forms.Label();
            this.lbChCnt = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnApplyCali = new System.Windows.Forms.Button();
            this.btnNotApplyCali = new System.Windows.Forms.Button();
            this.btnCaliCsvSave = new System.Windows.Forms.Button();
            this.btnCaliCsvAllSave = new System.Windows.Forms.Button();
            this.cbChargeIndex = new System.Windows.Forms.ComboBox();
            this.btnPlcCaliOn = new System.Windows.Forms.Button();
            this.btnPlcCaliOff = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.togManualOpen = new BCCustomControls.BCControls.BCToggleButton();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.btnJigOpen = new System.Windows.Forms.Button();
            this.togRunCh = new BCCustomControls.BCControls.BCToggleButton();
            this.btnClear = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cbCaliState = new System.Windows.Forms.ComboBox();
            this.cbCaliDataSel = new System.Windows.Forms.ComboBox();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvCaliData = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel26.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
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
            this.tableLayoutPanel9.Size = new System.Drawing.Size(1800, 680);
            this.tableLayoutPanel9.TabIndex = 4;
            // 
            // tableLayoutPanel26
            // 
            this.tableLayoutPanel26.ColumnCount = 2;
            this.tableLayoutPanel26.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 270F));
            this.tableLayoutPanel26.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel26.Controls.Add(this.tableLayoutPanel5, 1, 0);
            this.tableLayoutPanel26.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel26.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel26.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel26.Name = "tableLayoutPanel26";
            this.tableLayoutPanel26.RowCount = 1;
            this.tableLayoutPanel26.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel26.Size = new System.Drawing.Size(1800, 200);
            this.tableLayoutPanel26.TabIndex = 3;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel5.ColumnCount = 17;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Controls.Add(this.btnOpenFolder, 12, 1);
            this.tableLayoutPanel5.Controls.Add(this.label11, 14, 0);
            this.tableLayoutPanel5.Controls.Add(this.label10, 12, 0);
            this.tableLayoutPanel5.Controls.Add(this.label9, 10, 0);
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
            this.tableLayoutPanel5.Controls.Add(this.label4, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.label5, 3, 5);
            this.tableLayoutPanel5.Controls.Add(this.lbBdCnt, 2, 5);
            this.tableLayoutPanel5.Controls.Add(this.lbChCnt, 4, 5);
            this.tableLayoutPanel5.Controls.Add(this.btnStop, 8, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnApplyCali, 10, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnNotApplyCali, 10, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnCaliCsvSave, 12, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnCaliCsvAllSave, 12, 3);
            this.tableLayoutPanel5.Controls.Add(this.cbChargeIndex, 5, 5);
            this.tableLayoutPanel5.Controls.Add(this.btnPlcCaliOn, 7, 4);
            this.tableLayoutPanel5.Controls.Add(this.btnPlcCaliOff, 7, 5);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel3, 14, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnClear, 12, 5);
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
            this.tableLayoutPanel5.Size = new System.Drawing.Size(1524, 194);
            this.tableLayoutPanel5.TabIndex = 2;
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenFolder.ForeColor = System.Drawing.Color.White;
            this.btnOpenFolder.Location = new System.Drawing.Point(1102, 34);
            this.btnOpenFolder.Margin = new System.Windows.Forms.Padding(2);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(156, 28);
            this.btnOpenFolder.TabIndex = 69;
            this.btnOpenFolder.Text = "Open folder";
            this.btnOpenFolder.UseVisualStyleBackColor = false;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(1293, 3);
            this.label11.Margin = new System.Windows.Forms.Padding(3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(154, 26);
            this.label11.TabIndex = 67;
            this.label11.Text = "OPTION";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(1103, 3);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(154, 26);
            this.label10.TabIndex = 61;
            this.label10.Text = "File save(*.CSV)";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(913, 3);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(154, 26);
            this.label9.TabIndex = 60;
            this.label9.Text = "Apply";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbCaliProcessCh
            // 
            this.lbCaliProcessCh.AutoSize = true;
            this.lbCaliProcessCh.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lbCaliProcessCh, 2);
            this.lbCaliProcessCh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliProcessCh.Location = new System.Drawing.Point(295, 128);
            this.lbCaliProcessCh.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliProcessCh.Name = "lbCaliProcessCh";
            this.lbCaliProcessCh.Size = new System.Drawing.Size(202, 29);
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
            this.lbCaliProcess.Location = new System.Drawing.Point(87, 128);
            this.lbCaliProcess.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliProcess.Name = "lbCaliProcess";
            this.lbCaliProcess.Size = new System.Drawing.Size(202, 29);
            this.lbCaliProcess.TabIndex = 58;
            this.lbCaliProcess.Text = "-";
            this.lbCaliProcess.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbCaliStatus
            // 
            this.lbCaliStatus.AutoSize = true;
            this.lbCaliStatus.BackColor = System.Drawing.Color.Gray;
            this.lbCaliStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCaliStatus.Location = new System.Drawing.Point(191, 64);
            this.lbCaliStatus.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliStatus.Name = "lbCaliStatus";
            this.lbCaliStatus.Size = new System.Drawing.Size(98, 29);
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
            this.lbCaliStatus2.Location = new System.Drawing.Point(191, 35);
            this.lbCaliStatus2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbCaliStatus2.Name = "lbCaliStatus2";
            this.lbCaliStatus2.Size = new System.Drawing.Size(98, 29);
            this.lbCaliStatus2.TabIndex = 25;
            this.lbCaliStatus2.Text = "Process Status";
            this.lbCaliStatus2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnStart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(722, 34);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(156, 28);
            this.btnStart.TabIndex = 42;
            this.btnStart.Text = "Cali. Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnOperate_Click);
            // 
            // btnSetPoint
            // 
            this.btnSetPoint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSetPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSetPoint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetPoint.ForeColor = System.Drawing.Color.White;
            this.btnSetPoint.Location = new System.Drawing.Point(532, 66);
            this.btnSetPoint.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetPoint.Name = "btnSetPoint";
            this.btnSetPoint.Size = new System.Drawing.Size(156, 28);
            this.btnSetPoint.TabIndex = 41;
            this.btnSetPoint.Text = "Gap Range Set";
            this.btnSetPoint.UseVisualStyleBackColor = false;
            this.btnSetPoint.Click += new System.EventHandler(this.btnSetPoint_Click);
            // 
            // btnSetErrorRange
            // 
            this.btnSetErrorRange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSetErrorRange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSetErrorRange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetErrorRange.ForeColor = System.Drawing.Color.White;
            this.btnSetErrorRange.Location = new System.Drawing.Point(532, 34);
            this.btnSetErrorRange.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetErrorRange.Name = "btnSetErrorRange";
            this.btnSetErrorRange.Size = new System.Drawing.Size(156, 28);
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
            this.lbCaliMode.Location = new System.Drawing.Point(87, 64);
            this.lbCaliMode.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbCaliMode.Name = "lbCaliMode";
            this.lbCaliMode.Size = new System.Drawing.Size(98, 29);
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
            this.lbCaliMode2.Location = new System.Drawing.Point(87, 35);
            this.lbCaliMode2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbCaliMode2.Name = "lbCaliMode2";
            this.lbCaliMode2.Size = new System.Drawing.Size(98, 29);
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
            this.lbOperationJig2.Location = new System.Drawing.Point(295, 35);
            this.lbOperationJig2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbOperationJig2.Name = "lbOperationJig2";
            this.lbOperationJig2.Size = new System.Drawing.Size(98, 29);
            this.lbOperationJig2.TabIndex = 27;
            this.lbOperationJig2.Text = "Jig State";
            this.lbOperationJig2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbOperationJig
            // 
            this.lbOperationJig.AutoSize = true;
            this.lbOperationJig.BackColor = System.Drawing.Color.White;
            this.lbOperationJig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationJig.Location = new System.Drawing.Point(295, 64);
            this.lbOperationJig.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbOperationJig.Name = "lbOperationJig";
            this.lbOperationJig.Size = new System.Drawing.Size(98, 29);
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
            this.lbOperationTray2.Location = new System.Drawing.Point(399, 35);
            this.lbOperationTray2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.lbOperationTray2.Name = "lbOperationTray2";
            this.lbOperationTray2.Size = new System.Drawing.Size(98, 29);
            this.lbOperationTray2.TabIndex = 29;
            this.lbOperationTray2.Text = "Tray In";
            this.lbOperationTray2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lbOperationTray
            // 
            this.lbOperationTray.AutoSize = true;
            this.lbOperationTray.BackColor = System.Drawing.Color.White;
            this.lbOperationTray.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationTray.Location = new System.Drawing.Point(399, 64);
            this.lbOperationTray.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.lbOperationTray.Name = "lbOperationTray";
            this.lbOperationTray.Size = new System.Drawing.Size(98, 29);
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
            this.lbRTStepStatus.Location = new System.Drawing.Point(87, 3);
            this.lbRTStepStatus.Margin = new System.Windows.Forms.Padding(3);
            this.lbRTStepStatus.Name = "lbRTStepStatus";
            this.lbRTStepStatus.Size = new System.Drawing.Size(410, 26);
            this.lbRTStepStatus.TabIndex = 38;
            this.lbRTStepStatus.Text = "Stage Info";
            this.lbRTStepStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(533, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 26);
            this.label1.TabIndex = 39;
            this.label1.Text = "Setting";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(723, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 26);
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
            this.label7.Location = new System.Drawing.Point(295, 99);
            this.label7.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(202, 29);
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
            this.label6.Location = new System.Drawing.Point(87, 99);
            this.label6.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(202, 29);
            this.label6.TabIndex = 56;
            this.label6.Text = "Cali. Process";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(87, 163);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 27);
            this.label4.TabIndex = 47;
            this.label4.Text = "Board count :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(295, 163);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 27);
            this.label5.TabIndex = 48;
            this.label5.Text = "Channel count :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbBdCnt
            // 
            this.lbBdCnt.AutoSize = true;
            this.lbBdCnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbBdCnt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBdCnt.Location = new System.Drawing.Point(191, 163);
            this.lbBdCnt.Margin = new System.Windows.Forms.Padding(3);
            this.lbBdCnt.Name = "lbBdCnt";
            this.lbBdCnt.Size = new System.Drawing.Size(98, 27);
            this.lbBdCnt.TabIndex = 49;
            this.lbBdCnt.Text = "9";
            this.lbBdCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbChCnt
            // 
            this.lbChCnt.AutoSize = true;
            this.lbChCnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbChCnt.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbChCnt.Location = new System.Drawing.Point(399, 163);
            this.lbChCnt.Margin = new System.Windows.Forms.Padding(3);
            this.lbChCnt.Name = "lbChCnt";
            this.lbChCnt.Size = new System.Drawing.Size(98, 27);
            this.lbChCnt.TabIndex = 50;
            this.lbChCnt.Text = "72";
            this.lbChCnt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(722, 66);
            this.btnStop.Margin = new System.Windows.Forms.Padding(2);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(156, 28);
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
            this.btnApplyCali.ForeColor = System.Drawing.Color.White;
            this.btnApplyCali.Location = new System.Drawing.Point(912, 34);
            this.btnApplyCali.Margin = new System.Windows.Forms.Padding(2);
            this.btnApplyCali.Name = "btnApplyCali";
            this.btnApplyCali.Size = new System.Drawing.Size(156, 28);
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
            this.btnNotApplyCali.ForeColor = System.Drawing.Color.White;
            this.btnNotApplyCali.Location = new System.Drawing.Point(912, 66);
            this.btnNotApplyCali.Margin = new System.Windows.Forms.Padding(2);
            this.btnNotApplyCali.Name = "btnNotApplyCali";
            this.btnNotApplyCali.Size = new System.Drawing.Size(156, 28);
            this.btnNotApplyCali.TabIndex = 63;
            this.btnNotApplyCali.Text = "Not applied";
            this.btnNotApplyCali.UseVisualStyleBackColor = false;
            this.btnNotApplyCali.Click += new System.EventHandler(this.btnCaliApply_Click);
            // 
            // btnCaliCsvSave
            // 
            this.btnCaliCsvSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCaliCsvSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaliCsvSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaliCsvSave.ForeColor = System.Drawing.Color.White;
            this.btnCaliCsvSave.Location = new System.Drawing.Point(1102, 66);
            this.btnCaliCsvSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnCaliCsvSave.Name = "btnCaliCsvSave";
            this.btnCaliCsvSave.Size = new System.Drawing.Size(156, 28);
            this.btnCaliCsvSave.TabIndex = 64;
            this.btnCaliCsvSave.Text = "Current Stage";
            this.btnCaliCsvSave.UseVisualStyleBackColor = false;
            this.btnCaliCsvSave.Click += new System.EventHandler(this.btnCaliCsvSave_Click);
            // 
            // btnCaliCsvAllSave
            // 
            this.btnCaliCsvAllSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCaliCsvAllSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaliCsvAllSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaliCsvAllSave.ForeColor = System.Drawing.Color.White;
            this.btnCaliCsvAllSave.Location = new System.Drawing.Point(1102, 98);
            this.btnCaliCsvAllSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnCaliCsvAllSave.Name = "btnCaliCsvAllSave";
            this.btnCaliCsvAllSave.Size = new System.Drawing.Size(156, 28);
            this.btnCaliCsvAllSave.TabIndex = 65;
            this.btnCaliCsvAllSave.Text = "All Stage";
            this.btnCaliCsvAllSave.UseVisualStyleBackColor = false;
            this.btnCaliCsvAllSave.Click += new System.EventHandler(this.btnCaliCsvSave_Click);
            // 
            // cbChargeIndex
            // 
            this.cbChargeIndex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbChargeIndex.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChargeIndex.FormattingEnabled = true;
            this.cbChargeIndex.Items.AddRange(new object[] {
            "Charge",
            "Discharge"});
            this.cbChargeIndex.Location = new System.Drawing.Point(503, 163);
            this.cbChargeIndex.Name = "cbChargeIndex";
            this.cbChargeIndex.Size = new System.Drawing.Size(24, 25);
            this.cbChargeIndex.TabIndex = 54;
            this.cbChargeIndex.Visible = false;
            // 
            // btnPlcCaliOn
            // 
            this.btnPlcCaliOn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnPlcCaliOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPlcCaliOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlcCaliOn.ForeColor = System.Drawing.Color.White;
            this.btnPlcCaliOn.Location = new System.Drawing.Point(692, 130);
            this.btnPlcCaliOn.Margin = new System.Windows.Forms.Padding(2);
            this.btnPlcCaliOn.Name = "btnPlcCaliOn";
            this.btnPlcCaliOn.Size = new System.Drawing.Size(26, 28);
            this.btnPlcCaliOn.TabIndex = 51;
            this.btnPlcCaliOn.Text = "PLC Power On";
            this.btnPlcCaliOn.UseVisualStyleBackColor = false;
            this.btnPlcCaliOn.Visible = false;
            this.btnPlcCaliOn.Click += new System.EventHandler(this.btnOperate_Click);
            // 
            // btnPlcCaliOff
            // 
            this.btnPlcCaliOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnPlcCaliOff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPlcCaliOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlcCaliOff.ForeColor = System.Drawing.Color.White;
            this.btnPlcCaliOff.Location = new System.Drawing.Point(692, 162);
            this.btnPlcCaliOff.Margin = new System.Windows.Forms.Padding(2);
            this.btnPlcCaliOff.Name = "btnPlcCaliOff";
            this.btnPlcCaliOff.Size = new System.Drawing.Size(26, 29);
            this.btnPlcCaliOff.TabIndex = 52;
            this.btnPlcCaliOff.Text = "PLC Power Off";
            this.btnPlcCaliOff.UseVisualStyleBackColor = false;
            this.btnPlcCaliOff.Visible = false;
            this.btnPlcCaliOff.Click += new System.EventHandler(this.btnOperate_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.togManualOpen, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.label14, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label16, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.btnJigOpen, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.togRunCh, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(1290, 32);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 7;
            this.tableLayoutPanel5.SetRowSpan(this.tableLayoutPanel3, 5);
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(160, 161);
            this.tableLayoutPanel3.TabIndex = 68;
            // 
            // togManualOpen
            // 
            this.togManualOpen.BackColor = System.Drawing.Color.White;
            this.togManualOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togManualOpen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togManualOpen.FbOffColor = System.Drawing.Color.Silver;
            this.togManualOpen.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togManualOpen.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togManualOpen.Location = new System.Drawing.Point(30, 94);
            this.togManualOpen.Margin = new System.Windows.Forms.Padding(30, 3, 30, 3);
            this.togManualOpen.MinimumSize = new System.Drawing.Size(45, 22);
            this.togManualOpen.Name = "togManualOpen";
            this.togManualOpen.OffBackColor = System.Drawing.Color.Maroon;
            this.togManualOpen.OffText = "  Drive Disable";
            this.togManualOpen.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togManualOpen.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togManualOpen.OnText = "  Drive Enable";
            this.togManualOpen.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togManualOpen.Size = new System.Drawing.Size(100, 26);
            this.togManualOpen.TabIndex = 70;
            this.togManualOpen.ThinButton = false;
            this.togManualOpen.UseRound = true;
            this.togManualOpen.UseText = false;
            this.togManualOpen.UseVisualStyleBackColor = false;
            this.togManualOpen.Visible = false;
            this.togManualOpen.CheckedChanged += new System.EventHandler(this.togManualOpen_CheckedChanged);
            // 
            // label14
            // 
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(3, 67);
            this.label14.Margin = new System.Windows.Forms.Padding(3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(154, 1);
            this.label14.TabIndex = 0;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(3, 3);
            this.label15.Margin = new System.Windows.Forms.Padding(3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(154, 26);
            this.label15.TabIndex = 1;
            this.label15.Text = "Screen to\r\nrunning Channel";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(3, 72);
            this.label16.Margin = new System.Windows.Forms.Padding(3);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(154, 16);
            this.label16.TabIndex = 2;
            this.label16.Text = "Jig Manual Open";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label16.Visible = false;
            // 
            // btnJigOpen
            // 
            this.btnJigOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnJigOpen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnJigOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJigOpen.ForeColor = System.Drawing.Color.White;
            this.btnJigOpen.Location = new System.Drawing.Point(3, 126);
            this.btnJigOpen.Name = "btnJigOpen";
            this.btnJigOpen.Size = new System.Drawing.Size(154, 26);
            this.btnJigOpen.TabIndex = 66;
            this.btnJigOpen.Text = "Jig Open";
            this.btnJigOpen.UseVisualStyleBackColor = false;
            this.btnJigOpen.Visible = false;
            this.btnJigOpen.Click += new System.EventHandler(this.btnJigOpen_Click);
            // 
            // togRunCh
            // 
            this.togRunCh.BackColor = System.Drawing.Color.White;
            this.togRunCh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togRunCh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togRunCh.FbOffColor = System.Drawing.Color.Silver;
            this.togRunCh.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togRunCh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togRunCh.Location = new System.Drawing.Point(30, 35);
            this.togRunCh.Margin = new System.Windows.Forms.Padding(30, 3, 30, 3);
            this.togRunCh.MinimumSize = new System.Drawing.Size(45, 22);
            this.togRunCh.Name = "togRunCh";
            this.togRunCh.OffBackColor = System.Drawing.Color.Maroon;
            this.togRunCh.OffText = "  Drive Disable";
            this.togRunCh.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togRunCh.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togRunCh.OnText = "  Drive Enable";
            this.togRunCh.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togRunCh.Size = new System.Drawing.Size(100, 26);
            this.togRunCh.TabIndex = 69;
            this.togRunCh.ThinButton = false;
            this.togRunCh.UseRound = true;
            this.togRunCh.UseText = false;
            this.togRunCh.UseVisualStyleBackColor = false;
            this.togRunCh.CheckedChanged += new System.EventHandler(this.togRunCh_CheckedChanged);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(1102, 162);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(156, 29);
            this.btnClear.TabIndex = 55;
            this.btnClear.Text = "Data Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Visible = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58.5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 41.5F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(270, 200);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.7037F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.2963F));
            this.tableLayoutPanel2.Controls.Add(this.label12, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label13, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.cbCaliState, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.cbCaliDataSel, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 117);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(270, 83);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(3, 3);
            this.label12.Margin = new System.Windows.Forms.Padding(3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(138, 26);
            this.label12.TabIndex = 0;
            this.label12.Text = "Before/After Calibration";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(3, 35);
            this.label13.Margin = new System.Windows.Forms.Padding(3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(138, 26);
            this.label13.TabIndex = 1;
            this.label13.Text = "Volt/Curr";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // cbCaliState
            // 
            this.cbCaliState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbCaliState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCaliState.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCaliState.FormattingEnabled = true;
            this.cbCaliState.Items.AddRange(new object[] {
            "Before Cali",
            "After Cali"});
            this.cbCaliState.Location = new System.Drawing.Point(147, 3);
            this.cbCaliState.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cbCaliState.Name = "cbCaliState";
            this.cbCaliState.Size = new System.Drawing.Size(115, 25);
            this.cbCaliState.TabIndex = 2;
            this.cbCaliState.SelectedIndexChanged += new System.EventHandler(this.cbCaliDataSel_SelectedIndexChanged);
            // 
            // cbCaliDataSel
            // 
            this.cbCaliDataSel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbCaliDataSel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCaliDataSel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbCaliDataSel.FormattingEnabled = true;
            this.cbCaliDataSel.Items.AddRange(new object[] {
            "Volt.",
            "Curr Charge.",
            "Curr Discharge."});
            this.cbCaliDataSel.Location = new System.Drawing.Point(147, 35);
            this.cbCaliDataSel.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.cbCaliDataSel.Name = "cbCaliDataSel";
            this.cbCaliDataSel.Size = new System.Drawing.Size(115, 25);
            this.cbCaliDataSel.TabIndex = 3;
            this.cbCaliDataSel.SelectedIndexChanged += new System.EventHandler(this.cbCaliDataSel_SelectedIndexChanged);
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
            this.groupBox10.Size = new System.Drawing.Size(1797, 480);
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
            this.tableLayoutPanel12.Size = new System.Drawing.Size(1791, 458);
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
            this.dgvCaliData.Size = new System.Drawing.Size(1787, 455);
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
            // timerRealData
            // 
            this.timerRealData.Interval = 200;
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Ch";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 32;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "Result";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn9.HeaderText = "Current Point-2";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn10.HeaderText = "Current Point-3";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn11.HeaderText = "Current Point-4";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn12.HeaderText = "Current Point-5";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            this.dataGridViewTextBoxColumn12.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn13.HeaderText = "Current Point-6";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.ReadOnly = true;
            this.dataGridViewTextBoxColumn13.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn13.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn14.HeaderText = "Current Point-7";
            this.dataGridViewTextBoxColumn14.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.ReadOnly = true;
            this.dataGridViewTextBoxColumn14.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn15.HeaderText = "Current Point-8";
            this.dataGridViewTextBoxColumn15.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.ReadOnly = true;
            this.dataGridViewTextBoxColumn15.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn15.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn16
            // 
            this.dataGridViewTextBoxColumn16.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn16.HeaderText = "Current Point-9";
            this.dataGridViewTextBoxColumn16.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            this.dataGridViewTextBoxColumn16.ReadOnly = true;
            this.dataGridViewTextBoxColumn16.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn16.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn17
            // 
            this.dataGridViewTextBoxColumn17.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn17.HeaderText = "Current Point-10";
            this.dataGridViewTextBoxColumn17.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            this.dataGridViewTextBoxColumn17.ReadOnly = true;
            this.dataGridViewTextBoxColumn17.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn17.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // CalibrationInfoControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel9);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "CalibrationInfoControl";
            this.Size = new System.Drawing.Size(1800, 680);
            this.Load += new System.EventHandler(this.CalibrationInfoControl_Load);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel26.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.tableLayoutPanel12.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCaliData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;
        private System.Windows.Forms.DataGridView dgvCaliData;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel26;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Button btnClear;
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
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbBdCnt;
        private System.Windows.Forms.Label lbChCnt;
        private System.Windows.Forms.Button btnPlcCaliOn;
        private System.Windows.Forms.Button btnPlcCaliOff;
        private System.Windows.Forms.ComboBox cbChargeIndex;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Timer timerRealData;
        private System.Windows.Forms.Label lbCaliProcessCh;
        private System.Windows.Forms.Label lbCaliProcess;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnApplyCali;
        private System.Windows.Forms.Button btnNotApplyCali;
        private System.Windows.Forms.Button btnCaliCsvSave;
        private System.Windows.Forms.Button btnCaliCsvAllSave;
        private System.Windows.Forms.Button btnJigOpen;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbCaliState;
        private System.Windows.Forms.ComboBox cbCaliDataSel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        public BCCustomControls.BCControls.BCToggleButton togRunCh;
        public BCCustomControls.BCControls.BCToggleButton togManualOpen;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Button btnOpenFolder;
    }
}
