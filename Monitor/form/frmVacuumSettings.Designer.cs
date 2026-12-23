
namespace Monitor.form
{
    partial class frmVacuumSettings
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.nbSvrTimeout = new System.Windows.Forms.NumericUpDown();
            this.tbSvrRange = new System.Windows.Forms.TextBox();
            this.nbSvrTime = new System.Windows.Forms.NumericUpDown();
            this.nbSvrStep = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.tbBlockCheckTime = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbBlockVacuLower = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbBlockVacuUpper = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbBlockVacuValue = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cbBlockage = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.tbLeakageRangeSVR = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tbLeakageTimeoutSVR = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbLeakageCheckTimeSMC = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbLeakageRangeSMC = new System.Windows.Forms.TextBox();
            this.tbLeakVacuValue = new System.Windows.Forms.TextBox();
            this.cbLeakage = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nbSvrTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbSvrTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbSvrStep)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 224F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 164F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 57F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(345, 644);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel5);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 423);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(339, 158);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Servo Valve Settings";
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel5.Controls.Add(this.nbSvrTimeout, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.tbSvrRange, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.nbSvrTime, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.nbSvrStep, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.label11, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.label12, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.label13, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.label14, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 5;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(333, 132);
            this.tableLayoutPanel5.TabIndex = 0;
            // 
            // nbSvrTimeout
            // 
            this.nbSvrTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbSvrTimeout.Location = new System.Drawing.Point(202, 99);
            this.nbSvrTimeout.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nbSvrTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nbSvrTimeout.Name = "nbSvrTimeout";
            this.nbSvrTimeout.Size = new System.Drawing.Size(128, 27);
            this.nbSvrTimeout.TabIndex = 36;
            this.nbSvrTimeout.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // tbSvrRange
            // 
            this.tbSvrRange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbSvrRange.Location = new System.Drawing.Point(202, 67);
            this.tbSvrRange.Name = "tbSvrRange";
            this.tbSvrRange.Size = new System.Drawing.Size(128, 27);
            this.tbSvrRange.TabIndex = 35;
            this.tbSvrRange.Text = "1";
            this.tbSvrRange.Validated += new System.EventHandler(this.tbSvrRange_Validated);
            // 
            // nbSvrTime
            // 
            this.nbSvrTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbSvrTime.Location = new System.Drawing.Point(202, 35);
            this.nbSvrTime.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nbSvrTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nbSvrTime.Name = "nbSvrTime";
            this.nbSvrTime.Size = new System.Drawing.Size(128, 27);
            this.nbSvrTime.TabIndex = 34;
            this.nbSvrTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nbSvrStep
            // 
            this.nbSvrStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbSvrStep.Location = new System.Drawing.Point(202, 3);
            this.nbSvrStep.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nbSvrStep.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nbSvrStep.Name = "nbSvrStep";
            this.nbSvrStep.Size = new System.Drawing.Size(128, 27);
            this.nbSvrStep.TabIndex = 33;
            this.nbSvrStep.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(1, 98);
            this.label11.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(197, 28);
            this.label11.TabIndex = 29;
            this.label11.Text = "Timeout(ms) :";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(1, 66);
            this.label12.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(197, 28);
            this.label12.TabIndex = 27;
            this.label12.Text = "Range :";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(1, 34);
            this.label13.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(197, 28);
            this.label13.TabIndex = 21;
            this.label13.Text = "Time(ms) :";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(1, 2);
            this.label14.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(197, 28);
            this.label14.TabIndex = 20;
            this.label14.Text = "Step :";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnClose, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnSave, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 584);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(345, 57);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(174, 3);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(169, 51);
            this.btnClose.TabIndex = 30;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(2, 3);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(168, 51);
            this.btnSave.TabIndex = 25;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(339, 190);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Blockage Check";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel3.Controls.Add(this.label6, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.tbBlockCheckTime, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.label5, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.tbBlockVacuLower, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.tbBlockVacuUpper, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.tbBlockVacuValue, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.cbBlockage, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 6;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(333, 164);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(1, 130);
            this.label6.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(197, 28);
            this.label6.TabIndex = 26;
            this.label6.Text = "Check Time(sec) :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbBlockCheckTime
            // 
            this.tbBlockCheckTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbBlockCheckTime.Location = new System.Drawing.Point(202, 131);
            this.tbBlockCheckTime.Name = "tbBlockCheckTime";
            this.tbBlockCheckTime.Size = new System.Drawing.Size(128, 27);
            this.tbBlockCheckTime.TabIndex = 27;
            this.tbBlockCheckTime.Text = "30";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(1, 98);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(197, 28);
            this.label5.TabIndex = 24;
            this.label5.Text = "Lower Limit(kPa) :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbBlockVacuLower
            // 
            this.tbBlockVacuLower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbBlockVacuLower.Location = new System.Drawing.Point(202, 99);
            this.tbBlockVacuLower.Name = "tbBlockVacuLower";
            this.tbBlockVacuLower.Size = new System.Drawing.Size(128, 27);
            this.tbBlockVacuLower.TabIndex = 25;
            this.tbBlockVacuLower.Text = "-35";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(1, 66);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 28);
            this.label1.TabIndex = 21;
            this.label1.Text = "Upper Limit(kPa) :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbBlockVacuUpper
            // 
            this.tbBlockVacuUpper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbBlockVacuUpper.Location = new System.Drawing.Point(202, 67);
            this.tbBlockVacuUpper.Name = "tbBlockVacuUpper";
            this.tbBlockVacuUpper.Size = new System.Drawing.Size(128, 27);
            this.tbBlockVacuUpper.TabIndex = 23;
            this.tbBlockVacuUpper.Text = "-25";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(1, 34);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 28);
            this.label2.TabIndex = 20;
            this.label2.Text = "Set Vacuum Value(kPa) :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbBlockVacuValue
            // 
            this.tbBlockVacuValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbBlockVacuValue.Location = new System.Drawing.Point(202, 35);
            this.tbBlockVacuValue.Name = "tbBlockVacuValue";
            this.tbBlockVacuValue.Size = new System.Drawing.Size(128, 27);
            this.tbBlockVacuValue.TabIndex = 22;
            this.tbBlockVacuValue.Text = "-80";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label15.Location = new System.Drawing.Point(1, 2);
            this.label15.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(197, 28);
            this.label15.TabIndex = 31;
            this.label15.Text = "Blockage Enable";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbBlockage
            // 
            this.cbBlockage.AutoSize = true;
            this.cbBlockage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbBlockage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbBlockage.Location = new System.Drawing.Point(202, 3);
            this.cbBlockage.Name = "cbBlockage";
            this.cbBlockage.Size = new System.Drawing.Size(128, 26);
            this.cbBlockage.TabIndex = 33;
            this.cbBlockage.UseVisualStyleBackColor = true;
            this.cbBlockage.CheckedChanged += new System.EventHandler(this.cbBlockage_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel4);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 199);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(339, 218);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Leakage Check";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel4.Controls.Add(this.label10, 0, 5);
            this.tableLayoutPanel4.Controls.Add(this.tbLeakageRangeSVR, 1, 5);
            this.tableLayoutPanel4.Controls.Add(this.label8, 0, 4);
            this.tableLayoutPanel4.Controls.Add(this.tbLeakageTimeoutSVR, 1, 4);
            this.tableLayoutPanel4.Controls.Add(this.label7, 0, 3);
            this.tableLayoutPanel4.Controls.Add(this.tbLeakageCheckTimeSMC, 1, 3);
            this.tableLayoutPanel4.Controls.Add(this.label4, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.tbLeakageRangeSMC, 1, 2);
            this.tableLayoutPanel4.Controls.Add(this.tbLeakVacuValue, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.cbLeakage, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.label9, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 23);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 6;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(333, 192);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(1, 162);
            this.label10.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(197, 28);
            this.label10.TabIndex = 34;
            this.label10.Text = "SVR Range(± kPa) :";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbLeakageRangeSVR
            // 
            this.tbLeakageRangeSVR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLeakageRangeSVR.Location = new System.Drawing.Point(202, 163);
            this.tbLeakageRangeSVR.Name = "tbLeakageRangeSVR";
            this.tbLeakageRangeSVR.Size = new System.Drawing.Size(128, 27);
            this.tbLeakageRangeSVR.TabIndex = 32;
            this.tbLeakageRangeSVR.Text = "1";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(1, 130);
            this.label8.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(197, 28);
            this.label8.TabIndex = 29;
            this.label8.Text = "SVR Timeout(sec) :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbLeakageTimeoutSVR
            // 
            this.tbLeakageTimeoutSVR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLeakageTimeoutSVR.Location = new System.Drawing.Point(202, 131);
            this.tbLeakageTimeoutSVR.Name = "tbLeakageTimeoutSVR";
            this.tbLeakageTimeoutSVR.Size = new System.Drawing.Size(128, 27);
            this.tbLeakageTimeoutSVR.TabIndex = 30;
            this.tbLeakageTimeoutSVR.Text = "10";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(1, 98);
            this.label7.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(197, 28);
            this.label7.TabIndex = 27;
            this.label7.Text = "SMC Check Time(sec) :";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbLeakageCheckTimeSMC
            // 
            this.tbLeakageCheckTimeSMC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLeakageCheckTimeSMC.Location = new System.Drawing.Point(202, 99);
            this.tbLeakageCheckTimeSMC.Name = "tbLeakageCheckTimeSMC";
            this.tbLeakageCheckTimeSMC.Size = new System.Drawing.Size(128, 27);
            this.tbLeakageCheckTimeSMC.TabIndex = 28;
            this.tbLeakageCheckTimeSMC.Text = "30";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(1, 66);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(197, 28);
            this.label4.TabIndex = 21;
            this.label4.Text = "SMC Pass Range(± kPa) :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbLeakageRangeSMC
            // 
            this.tbLeakageRangeSMC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLeakageRangeSMC.Location = new System.Drawing.Point(202, 67);
            this.tbLeakageRangeSMC.Name = "tbLeakageRangeSMC";
            this.tbLeakageRangeSMC.Size = new System.Drawing.Size(128, 27);
            this.tbLeakageRangeSMC.TabIndex = 23;
            this.tbLeakageRangeSMC.Text = "0.5";
            // 
            // tbLeakVacuValue
            // 
            this.tbLeakVacuValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLeakVacuValue.Location = new System.Drawing.Point(202, 35);
            this.tbLeakVacuValue.Name = "tbLeakVacuValue";
            this.tbLeakVacuValue.Size = new System.Drawing.Size(128, 27);
            this.tbLeakVacuValue.TabIndex = 22;
            this.tbLeakVacuValue.Text = "-80";
            // 
            // cbLeakage
            // 
            this.cbLeakage.AutoSize = true;
            this.cbLeakage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbLeakage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbLeakage.Location = new System.Drawing.Point(202, 3);
            this.cbLeakage.Name = "cbLeakage";
            this.cbLeakage.Size = new System.Drawing.Size(128, 26);
            this.cbLeakage.TabIndex = 33;
            this.cbLeakage.UseVisualStyleBackColor = true;
            this.cbLeakage.CheckedChanged += new System.EventHandler(this.cbLeakage_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(1, 34);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(197, 28);
            this.label3.TabIndex = 20;
            this.label3.Text = "Set Vacuum Value(kPa) :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(1, 2);
            this.label9.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(197, 28);
            this.label9.TabIndex = 31;
            this.label9.Text = "Leakage Enable";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmVacuumSettings
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(345, 644);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "frmVacuumSettings";
            this.ShowIcon = false;
            this.Text = "Vacuum Settings";
            this.Load += new System.EventHandler(this.frmVacuumSettings_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nbSvrTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbSvrTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nbSvrStep)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbBlockVacuValue;
        private System.Windows.Forms.TextBox tbBlockVacuUpper;
        private System.Windows.Forms.TextBox tbLeakVacuValue;
        private System.Windows.Forms.TextBox tbLeakageRangeSMC;
        private System.Windows.Forms.TextBox tbBlockVacuLower;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbBlockCheckTime;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbLeakageCheckTimeSMC;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbLeakageRangeSVR;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbLeakageTimeoutSVR;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown nbSvrStep;
        private System.Windows.Forms.NumericUpDown nbSvrTime;
        private System.Windows.Forms.TextBox tbSvrRange;
        private System.Windows.Forms.NumericUpDown nbSvrTimeout;
        private System.Windows.Forms.CheckBox cbLeakage;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckBox cbBlockage;
    }
}