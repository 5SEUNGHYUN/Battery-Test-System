
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class FanControl_New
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
            this.tableLayoutPanel31 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox13 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.btnFanAllApply = new BCCustomControls.BCControls.BCButton();
            this.btnFanApply = new BCCustomControls.BCControls.BCButton();
            this.label18 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.btbFanGroupEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.label24 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.cbFanCtrlGrp = new System.Windows.Forms.ComboBox();
            this.cbFanTempCondition = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
            this.lbAmbientFanAutoEnable = new System.Windows.Forms.Label();
            this.btbAmbientFanAutoEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.mtbFanTempSensorNum = new System.Windows.Forms.MaskedTextBox();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.lbFanAutoEnable = new System.Windows.Forms.Label();
            this.btbFanAutoEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel31.SuspendLayout();
            this.groupBox13.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            this.tableLayoutPanel11.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel31
            // 
            this.tableLayoutPanel31.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel31.ColumnCount = 1;
            this.tableLayoutPanel31.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.70086F));
            this.tableLayoutPanel31.Controls.Add(this.groupBox13, 0, 0);
            this.tableLayoutPanel31.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel31.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel31.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.tableLayoutPanel31.Name = "tableLayoutPanel31";
            this.tableLayoutPanel31.RowCount = 1;
            this.tableLayoutPanel31.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel31.Size = new System.Drawing.Size(433, 644);
            this.tableLayoutPanel31.TabIndex = 3;
            // 
            // groupBox13
            // 
            this.groupBox13.Controls.Add(this.panel1);
            this.groupBox13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox13.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox13.Location = new System.Drawing.Point(4, 4);
            this.groupBox13.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.groupBox13.Name = "groupBox13";
            this.groupBox13.Padding = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.groupBox13.Size = new System.Drawing.Size(425, 640);
            this.groupBox13.TabIndex = 0;
            this.groupBox13.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel8);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(417, 619);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.AutoScroll = true;
            this.tableLayoutPanel8.AutoSize = true;
            this.tableLayoutPanel8.ColumnCount = 4;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel8.Controls.Add(this.btnFanAllApply, 0, 10);
            this.tableLayoutPanel8.Controls.Add(this.btnFanApply, 0, 9);
            this.tableLayoutPanel8.Controls.Add(this.label18, 0, 7);
            this.tableLayoutPanel8.Controls.Add(this.label20, 0, 6);
            this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel12, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.label21, 0, 3);
            this.tableLayoutPanel8.Controls.Add(this.label22, 0, 4);
            this.tableLayoutPanel8.Controls.Add(this.cbFanCtrlGrp, 1, 4);
            this.tableLayoutPanel8.Controls.Add(this.cbFanTempCondition, 1, 6);
            this.tableLayoutPanel8.Controls.Add(this.label23, 0, 5);
            this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel11, 0, 2);
            this.tableLayoutPanel8.Controls.Add(this.mtbFanTempSensorNum, 2, 5);
            this.tableLayoutPanel8.Controls.Add(this.tableLayoutPanel10, 0, 1);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 12;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(417, 619);
            this.tableLayoutPanel8.TabIndex = 0;
            // 
            // btnFanAllApply
            // 
            this.btnFanAllApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanAllApply.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanAllApply.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnFanAllApply.BorderRadius = 5;
            this.btnFanAllApply.BorderSize = 0;
            this.tableLayoutPanel8.SetColumnSpan(this.btnFanAllApply, 4);
            this.btnFanAllApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFanAllApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanAllApply.FbOffColor = System.Drawing.Color.Silver;
            this.btnFanAllApply.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnFanAllApply.FlatAppearance.BorderSize = 0;
            this.btnFanAllApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFanAllApply.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanAllApply.ForeColor = System.Drawing.Color.White;
            this.btnFanAllApply.Location = new System.Drawing.Point(3, 586);
            this.btnFanAllApply.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.btnFanAllApply.Name = "btnFanAllApply";
            this.btnFanAllApply.Size = new System.Drawing.Size(411, 27);
            this.btnFanAllApply.TabIndex = 36;
            this.btnFanAllApply.Text = "Apply all Stages";
            this.btnFanAllApply.TextColor = System.Drawing.Color.White;
            this.btnFanAllApply.UseVisualStyleBackColor = false;
            this.btnFanAllApply.Click += new System.EventHandler(this.btnFanApply_Click);
            // 
            // btnFanApply
            // 
            this.btnFanApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanApply.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanApply.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnFanApply.BorderRadius = 5;
            this.btnFanApply.BorderSize = 0;
            this.tableLayoutPanel8.SetColumnSpan(this.btnFanApply, 4);
            this.btnFanApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFanApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanApply.FbOffColor = System.Drawing.Color.Silver;
            this.btnFanApply.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnFanApply.FlatAppearance.BorderSize = 0;
            this.btnFanApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFanApply.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanApply.ForeColor = System.Drawing.Color.White;
            this.btnFanApply.Location = new System.Drawing.Point(3, 556);
            this.btnFanApply.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.btnFanApply.Name = "btnFanApply";
            this.btnFanApply.Size = new System.Drawing.Size(411, 27);
            this.btnFanApply.TabIndex = 35;
            this.btnFanApply.Text = "Apply selected Stage";
            this.btnFanApply.TextColor = System.Drawing.Color.White;
            this.btnFanApply.UseVisualStyleBackColor = false;
            this.btnFanApply.Click += new System.EventHandler(this.btnFanApply_Click);
            // 
            // label18
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.label18, 4);
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Location = new System.Drawing.Point(4, 217);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 6, 4, 2);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(409, 17);
            this.label18.TabIndex = 33;
            this.label18.Text = "Fan speed settings for each temperature";
            this.label18.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label20
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.label20, 2);
            this.label20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label20.Location = new System.Drawing.Point(4, 185);
            this.label20.Margin = new System.Windows.Forms.Padding(4);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(200, 22);
            this.label20.TabIndex = 29;
            this.label20.Text = "Temp. Condition";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 2;
            this.tableLayoutPanel8.SetColumnSpan(this.tableLayoutPanel12, 4);
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.23577F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.76423F));
            this.tableLayoutPanel12.Controls.Add(this.btbFanGroupEnable, 0, 0);
            this.tableLayoutPanel12.Controls.Add(this.label24, 0, 0);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel12.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 1;
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Size = new System.Drawing.Size(417, 32);
            this.tableLayoutPanel12.TabIndex = 42;
            // 
            // btbFanGroupEnable
            // 
            this.btbFanGroupEnable.BackColor = System.Drawing.Color.Transparent;
            this.btbFanGroupEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btbFanGroupEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btbFanGroupEnable.FbOffColor = System.Drawing.Color.Silver;
            this.btbFanGroupEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btbFanGroupEnable.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btbFanGroupEnable.Location = new System.Drawing.Point(325, 3);
            this.btbFanGroupEnable.MinimumSize = new System.Drawing.Size(56, 26);
            this.btbFanGroupEnable.Name = "btbFanGroupEnable";
            this.btbFanGroupEnable.OffBackColor = System.Drawing.Color.Gray;
            this.btbFanGroupEnable.OffText = "Off";
            this.btbFanGroupEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.btbFanGroupEnable.OnBackColor = System.Drawing.Color.MediumTurquoise;
            this.btbFanGroupEnable.OnText = "On";
            this.btbFanGroupEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.btbFanGroupEnable.Size = new System.Drawing.Size(89, 26);
            this.btbFanGroupEnable.TabIndex = 25;
            this.btbFanGroupEnable.ThinButton = false;
            this.btbFanGroupEnable.UseRound = true;
            this.btbFanGroupEnable.UseText = false;
            this.btbFanGroupEnable.UseVisualStyleBackColor = false;
            this.btbFanGroupEnable.CheckedChanged += new System.EventHandler(this.Fan_Control_CheckChanged);
            // 
            // label24
            // 
            this.label24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label24.Location = new System.Drawing.Point(4, 4);
            this.label24.Margin = new System.Windows.Forms.Padding(4);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(314, 24);
            this.label24.TabIndex = 23;
            this.label24.Text = "Fan Group Control";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label21
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.label21, 4);
            this.label21.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label21.Location = new System.Drawing.Point(4, 102);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 6, 4, 2);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(409, 17);
            this.label21.TabIndex = 26;
            this.label21.Text = "Temperature sensor mapping by control group";
            this.label21.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label22
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.label22, 2);
            this.label22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label22.Location = new System.Drawing.Point(4, 125);
            this.label22.Margin = new System.Windows.Forms.Padding(4);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(200, 22);
            this.label22.TabIndex = 27;
            this.label22.Text = "Fan Control Group";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbFanCtrlGrp
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.cbFanCtrlGrp, 2);
            this.cbFanCtrlGrp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbFanCtrlGrp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFanCtrlGrp.FormattingEnabled = true;
            this.cbFanCtrlGrp.Items.AddRange(new object[] {
            "Battery Group #1",
            "Battery Group #2",
            "Battery Group #3",
            "Ambient Group #1",
            "Ambient Group #2"});
            this.cbFanCtrlGrp.Location = new System.Drawing.Point(212, 125);
            this.cbFanCtrlGrp.Margin = new System.Windows.Forms.Padding(4);
            this.cbFanCtrlGrp.Name = "cbFanCtrlGrp";
            this.cbFanCtrlGrp.Size = new System.Drawing.Size(201, 25);
            this.cbFanCtrlGrp.TabIndex = 28;
            // 
            // cbFanTempCondition
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.cbFanTempCondition, 2);
            this.cbFanTempCondition.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbFanTempCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFanTempCondition.FormattingEnabled = true;
            this.cbFanTempCondition.Items.AddRange(new object[] {
            "AVR",
            "MIN",
            "MAX"});
            this.cbFanTempCondition.Location = new System.Drawing.Point(212, 185);
            this.cbFanTempCondition.Margin = new System.Windows.Forms.Padding(4);
            this.cbFanTempCondition.Name = "cbFanTempCondition";
            this.cbFanTempCondition.Size = new System.Drawing.Size(201, 25);
            this.cbFanTempCondition.TabIndex = 30;
            // 
            // label23
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.label23, 2);
            this.label23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label23.Location = new System.Drawing.Point(4, 155);
            this.label23.Margin = new System.Windows.Forms.Padding(4);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(200, 22);
            this.label23.TabIndex = 32;
            this.label23.Text = "Temp. Sensor Numbers";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel11
            // 
            this.tableLayoutPanel11.ColumnCount = 2;
            this.tableLayoutPanel8.SetColumnSpan(this.tableLayoutPanel11, 4);
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.23577F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.76423F));
            this.tableLayoutPanel11.Controls.Add(this.lbAmbientFanAutoEnable, 0, 0);
            this.tableLayoutPanel11.Controls.Add(this.btbAmbientFanAutoEnable, 1, 0);
            this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel11.Location = new System.Drawing.Point(0, 64);
            this.tableLayoutPanel11.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel11.Name = "tableLayoutPanel11";
            this.tableLayoutPanel11.RowCount = 1;
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel11.Size = new System.Drawing.Size(417, 32);
            this.tableLayoutPanel11.TabIndex = 41;
            // 
            // lbAmbientFanAutoEnable
            // 
            this.lbAmbientFanAutoEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbAmbientFanAutoEnable.Location = new System.Drawing.Point(4, 4);
            this.lbAmbientFanAutoEnable.Margin = new System.Windows.Forms.Padding(4);
            this.lbAmbientFanAutoEnable.Name = "lbAmbientFanAutoEnable";
            this.lbAmbientFanAutoEnable.Size = new System.Drawing.Size(314, 24);
            this.lbAmbientFanAutoEnable.TabIndex = 22;
            this.lbAmbientFanAutoEnable.Text = "Ambient Fan control based on temperature";
            this.lbAmbientFanAutoEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btbAmbientFanAutoEnable
            // 
            this.btbAmbientFanAutoEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btbAmbientFanAutoEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btbAmbientFanAutoEnable.FbOffColor = System.Drawing.Color.Silver;
            this.btbAmbientFanAutoEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btbAmbientFanAutoEnable.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btbAmbientFanAutoEnable.Location = new System.Drawing.Point(325, 3);
            this.btbAmbientFanAutoEnable.MinimumSize = new System.Drawing.Size(56, 26);
            this.btbAmbientFanAutoEnable.Name = "btbAmbientFanAutoEnable";
            this.btbAmbientFanAutoEnable.OffBackColor = System.Drawing.Color.Gray;
            this.btbAmbientFanAutoEnable.OffText = "Off";
            this.btbAmbientFanAutoEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.btbAmbientFanAutoEnable.OnBackColor = System.Drawing.Color.MediumTurquoise;
            this.btbAmbientFanAutoEnable.OnText = "On";
            this.btbAmbientFanAutoEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.btbAmbientFanAutoEnable.Size = new System.Drawing.Size(89, 26);
            this.btbAmbientFanAutoEnable.TabIndex = 24;
            this.btbAmbientFanAutoEnable.ThinButton = false;
            this.btbAmbientFanAutoEnable.UseRound = true;
            this.btbAmbientFanAutoEnable.UseText = false;
            this.btbAmbientFanAutoEnable.UseVisualStyleBackColor = true;
            // 
            // mtbFanTempSensorNum
            // 
            this.tableLayoutPanel8.SetColumnSpan(this.mtbFanTempSensorNum, 2);
            this.mtbFanTempSensorNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mtbFanTempSensorNum.Location = new System.Drawing.Point(212, 155);
            this.mtbFanTempSensorNum.Margin = new System.Windows.Forms.Padding(4);
            this.mtbFanTempSensorNum.Mask = "00-00";
            this.mtbFanTempSensorNum.Name = "mtbFanTempSensorNum";
            this.mtbFanTempSensorNum.Size = new System.Drawing.Size(201, 24);
            this.mtbFanTempSensorNum.TabIndex = 45;
            this.mtbFanTempSensorNum.Text = "0124";
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.ColumnCount = 2;
            this.tableLayoutPanel8.SetColumnSpan(this.tableLayoutPanel10, 4);
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.23577F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.76423F));
            this.tableLayoutPanel10.Controls.Add(this.lbFanAutoEnable, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.btbFanAutoEnable, 1, 0);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(0, 32);
            this.tableLayoutPanel10.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 1;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(417, 32);
            this.tableLayoutPanel10.TabIndex = 40;
            // 
            // lbFanAutoEnable
            // 
            this.lbFanAutoEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbFanAutoEnable.Location = new System.Drawing.Point(4, 4);
            this.lbFanAutoEnable.Margin = new System.Windows.Forms.Padding(4);
            this.lbFanAutoEnable.Name = "lbFanAutoEnable";
            this.lbFanAutoEnable.Size = new System.Drawing.Size(314, 24);
            this.lbFanAutoEnable.TabIndex = 21;
            this.lbFanAutoEnable.Text = "Battery Fan control based on temperature";
            this.lbFanAutoEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btbFanAutoEnable
            // 
            this.btbFanAutoEnable.BackColor = System.Drawing.Color.Transparent;
            this.btbFanAutoEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btbFanAutoEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btbFanAutoEnable.FbOffColor = System.Drawing.Color.Silver;
            this.btbFanAutoEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btbFanAutoEnable.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btbFanAutoEnable.Location = new System.Drawing.Point(325, 3);
            this.btbFanAutoEnable.MinimumSize = new System.Drawing.Size(56, 26);
            this.btbFanAutoEnable.Name = "btbFanAutoEnable";
            this.btbFanAutoEnable.OffBackColor = System.Drawing.Color.Gray;
            this.btbFanAutoEnable.OffText = "Off";
            this.btbFanAutoEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.btbFanAutoEnable.OnBackColor = System.Drawing.Color.MediumTurquoise;
            this.btbFanAutoEnable.OnText = "On";
            this.btbFanAutoEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.btbFanAutoEnable.Size = new System.Drawing.Size(89, 26);
            this.btbFanAutoEnable.TabIndex = 23;
            this.btbFanAutoEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btbFanAutoEnable.ThinButton = false;
            this.btbFanAutoEnable.UseRound = true;
            this.btbFanAutoEnable.UseText = false;
            this.btbFanAutoEnable.UseVisualStyleBackColor = false;
            this.btbFanAutoEnable.CheckedChanged += new System.EventHandler(this.Fan_Control_CheckChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn1.FillWeight = 50F;
            this.dataGridViewTextBoxColumn1.HeaderText = "No";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.FillWeight = 74.11765F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Fan Speed(%)";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.FillWeight = 105.8824F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Upper Temperature(℃)";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn4.FillWeight = 50F;
            this.dataGridViewTextBoxColumn4.HeaderText = "No";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.FillWeight = 65.88235F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Fan Speed(%)";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn6.FillWeight = 94.11765F;
            this.dataGridViewTextBoxColumn6.HeaderText = "Upper Temperature(℃)";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FanControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel31);
            this.Name = "FanControl_New";
            this.Size = new System.Drawing.Size(433, 644);
            this.Load += new System.EventHandler(this.FanControl_New_Load);
            this.tableLayoutPanel31.ResumeLayout(false);
            this.groupBox13.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.tableLayoutPanel12.ResumeLayout(false);
            this.tableLayoutPanel11.ResumeLayout(false);
            this.tableLayoutPanel10.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel31;
        private System.Windows.Forms.GroupBox groupBox13;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private BCCustomControls.BCControls.BCButton btnFanAllApply;
        private BCCustomControls.BCControls.BCButton btnFanApply;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;
        private BCCustomControls.BCControls.BCToggleButton btbFanGroupEnable;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cbFanCtrlGrp;
        private System.Windows.Forms.ComboBox cbFanTempCondition;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel11;
        private System.Windows.Forms.Label lbAmbientFanAutoEnable;
        private System.Windows.Forms.MaskedTextBox mtbFanTempSensorNum;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        private System.Windows.Forms.Label lbFanAutoEnable;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        public BCCustomControls.BCControls.BCToggleButton btbAmbientFanAutoEnable;
        public BCCustomControls.BCControls.BCToggleButton btbFanAutoEnable;
    }
}
