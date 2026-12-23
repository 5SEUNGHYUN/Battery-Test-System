
namespace IPC_PC.Controls
{
    partial class PrePlcControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrePlcControl));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.imgPlcControl = new System.Windows.Forms.ImageList(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.togChargeModuleMcOn = new BCCustomControls.BCControls.BCToggleButton();
            this.bcLabel1 = new BCCustomControls.BCControls.BCLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.togHvPower = new BCCustomControls.BCControls.BCToggleButton();
            this.btnShowAlarm = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnEmergency = new BCCustomControls.BCControls.BCButton();
            this.btnAlarmReset = new BCCustomControls.BCControls.BCButton();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imgEmgChecks = new System.Windows.Forms.ImageList(this.components);
            this.timerInputView = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.togSideGuide = new BCCustomControls.BCControls.BCToggleButton();
            this.togPush = new BCCustomControls.BCControls.BCToggleButton();
            this.btnTrayDown = new BCCustomControls.BCControls.BCButton();
            this.togGuideUpDown = new BCCustomControls.BCControls.BCToggleButton();
            this.btnTrayUp = new BCCustomControls.BCControls.BCButton();
            this.btnJogHome = new BCCustomControls.BCControls.BCButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.togJogEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.bcLabel2 = new BCCustomControls.BCControls.BCLabel();
            this.tableLayoutPanelBase = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.togFan = new BCCustomControls.BCControls.BCToggleButton();
            this.togDoorlock1 = new BCCustomControls.BCControls.BCToggleButton();
            this.togDoorlock2 = new BCCustomControls.BCControls.BCToggleButton();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.bcLabel3 = new BCCustomControls.BCControls.BCLabel();
            this.txtTickCheckInterval = new BCCustomControls.BCControls.BCTextBox();
            this.bcLabel6 = new BCCustomControls.BCControls.BCLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnJigSet = new BCCustomControls.BCControls.BCButton();
            this.lblTickUpLimit = new BCCustomControls.BCControls.BCLabel();
            this.txtTrayUpTick = new BCCustomControls.BCControls.BCTextBox();
            this.cbTickControlEnable = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.labelCmdPos = new System.Windows.Forms.Label();
            this.labelCmdmm = new System.Windows.Forms.Label();
            this.bcLabel5 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel10 = new BCCustomControls.BCControls.BCLabel();
            this.labelActualmm = new System.Windows.Forms.Label();
            this.labelActualPos = new System.Windows.Forms.Label();
            this.bcLabelCurrentTickCount = new BCCustomControls.BCControls.BCLabel();
            this.labelCurrentTickCount = new System.Windows.Forms.Label();
            this.labelTestTickCount = new System.Windows.Forms.Label();
            this.timerMotorOperate = new System.Windows.Forms.Timer(this.components);
            this.timerTickPositionCheck = new System.Windows.Forms.Timer(this.components);
            this.timerTickUIRenew = new System.Windows.Forms.Timer(this.components);
            this.timerAutoSeqQueue = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanelBase.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // imgPlcControl
            // 
            this.imgPlcControl.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgPlcControl.ImageStream")));
            this.imgPlcControl.TransparentColor = System.Drawing.Color.Transparent;
            this.imgPlcControl.Images.SetKeyName(0, "align14.png");
            this.imgPlcControl.Images.SetKeyName(1, "align23.png");
            this.imgPlcControl.Images.SetKeyName(2, "down.png");
            this.imgPlcControl.Images.SetKeyName(3, "download.png");
            this.imgPlcControl.Images.SetKeyName(4, "home.png");
            this.imgPlcControl.Images.SetKeyName(5, "level.png");
            this.imgPlcControl.Images.SetKeyName(6, "poweron.png");
            this.imgPlcControl.Images.SetKeyName(7, "reset.png");
            this.imgPlcControl.Images.SetKeyName(8, "tower.png");
            this.imgPlcControl.Images.SetKeyName(9, "up.png");
            this.imgPlcControl.Images.SetKeyName(10, "updown.png");
            this.imgPlcControl.Images.SetKeyName(11, "upload.png");
            this.imgPlcControl.Images.SetKeyName(12, "vacuum.png");
            this.imgPlcControl.Images.SetKeyName(13, "door.png");
            this.imgPlcControl.Images.SetKeyName(14, "damper.png");
            this.imgPlcControl.Images.SetKeyName(15, "shutter.png");
            this.imgPlcControl.Images.SetKeyName(16, "door_center.png");
            this.imgPlcControl.Images.SetKeyName(17, "door_side.png");
            this.imgPlcControl.Images.SetKeyName(18, "vacuum_main.png");
            this.imgPlcControl.Images.SetKeyName(19, "vent.png");
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(297, 150);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.SetColumnSpan(this.panel2, 4);
            this.panel2.Controls.Add(this.togChargeModuleMcOn);
            this.panel2.Controls.Add(this.bcLabel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.panel2.Location = new System.Drawing.Point(0, 30);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(297, 40);
            this.panel2.TabIndex = 19;
            // 
            // togChargeModuleMcOn
            // 
            this.togChargeModuleMcOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togChargeModuleMcOn.FbOffColor = System.Drawing.Color.Silver;
            this.togChargeModuleMcOn.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togChargeModuleMcOn.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togChargeModuleMcOn.Location = new System.Drawing.Point(7, 4);
            this.togChargeModuleMcOn.MinimumSize = new System.Drawing.Size(45, 22);
            this.togChargeModuleMcOn.Name = "togChargeModuleMcOn";
            this.togChargeModuleMcOn.OffBackColor = System.Drawing.Color.Gray;
            this.togChargeModuleMcOn.OffText = "  Drive Disable";
            this.togChargeModuleMcOn.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togChargeModuleMcOn.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togChargeModuleMcOn.OnText = "  Drive Enable";
            this.togChargeModuleMcOn.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togChargeModuleMcOn.Size = new System.Drawing.Size(50, 32);
            this.togChargeModuleMcOn.TabIndex = 0;
            this.togChargeModuleMcOn.ThinButton = false;
            this.togChargeModuleMcOn.UseRound = true;
            this.togChargeModuleMcOn.UseText = false;
            this.togChargeModuleMcOn.UseVisualStyleBackColor = true;
            this.togChargeModuleMcOn.CheckedChanged += new System.EventHandler(this.togChargeModuleMcOn_CheckedChanged);
            // 
            // bcLabel1
            // 
            this.bcLabel1.BackColor = System.Drawing.Color.White;
            this.bcLabel1.BackgroundColor = System.Drawing.Color.White;
            this.bcLabel1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel1.BorderRadius = 5;
            this.bcLabel1.BorderSize = 0;
            this.bcLabel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel1.ForeColor = System.Drawing.Color.Black;
            this.bcLabel1.Location = new System.Drawing.Point(65, 3);
            this.bcLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel1.Name = "bcLabel1";
            this.bcLabel1.Size = new System.Drawing.Size(150, 32);
            this.bcLabel1.TabIndex = 2;
            this.bcLabel1.Text = "Charge Module Mc On";
            this.bcLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bcLabel1.TextColor = System.Drawing.Color.Black;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel1.SetColumnSpan(this.label3, 4);
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(3, 3);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(291, 24);
            this.label3.TabIndex = 18;
            this.label3.Text = "Main Control";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel6, 4);
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Controls.Add(this.togHvPower, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.btnShowAlarm, 1, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 110);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(297, 40);
            this.tableLayoutPanel6.TabIndex = 10;
            // 
            // togHvPower
            // 
            this.togHvPower.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togHvPower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togHvPower.FbOffColor = System.Drawing.Color.Silver;
            this.togHvPower.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togHvPower.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togHvPower.ForeColor = System.Drawing.Color.Black;
            this.togHvPower.ImageIndex = 6;
            this.togHvPower.ImageList = this.imgPlcControl;
            this.togHvPower.Location = new System.Drawing.Point(3, 3);
            this.togHvPower.MinimumSize = new System.Drawing.Size(45, 22);
            this.togHvPower.Name = "togHvPower";
            this.togHvPower.OffBackColor = System.Drawing.Color.Silver;
            this.togHvPower.OffText = "Inverter Off";
            this.togHvPower.OffToggleColor = System.Drawing.Color.DimGray;
            this.togHvPower.OnBackColor = System.Drawing.Color.Silver;
            this.togHvPower.OnText = "Inverter On";
            this.togHvPower.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togHvPower.Size = new System.Drawing.Size(142, 34);
            this.togHvPower.TabIndex = 20;
            this.togHvPower.ThinButton = true;
            this.togHvPower.UseRound = false;
            this.togHvPower.UseText = true;
            this.togHvPower.UseVisualStyleBackColor = true;
            this.togHvPower.CheckedChanged += new System.EventHandler(this.togHvPower_CheckedChanged);
            // 
            // btnShowAlarm
            // 
            this.btnShowAlarm.BackColor = System.Drawing.Color.Silver;
            this.btnShowAlarm.BackgroundColor = System.Drawing.Color.Silver;
            this.btnShowAlarm.BorderColor = System.Drawing.Color.DimGray;
            this.btnShowAlarm.BorderRadius = 0;
            this.btnShowAlarm.BorderSize = 2;
            this.btnShowAlarm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAlarm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShowAlarm.FbOffColor = System.Drawing.Color.Silver;
            this.btnShowAlarm.FbOnColor = System.Drawing.Color.Silver;
            this.btnShowAlarm.FlatAppearance.BorderSize = 0;
            this.btnShowAlarm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnShowAlarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAlarm.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnShowAlarm.ForeColor = System.Drawing.Color.Black;
            this.btnShowAlarm.ImageIndex = 7;
            this.btnShowAlarm.Location = new System.Drawing.Point(151, 3);
            this.btnShowAlarm.Name = "btnShowAlarm";
            this.btnShowAlarm.Size = new System.Drawing.Size(143, 34);
            this.btnShowAlarm.TabIndex = 1;
            this.btnShowAlarm.Text = "Show Alarm";
            this.btnShowAlarm.TextColor = System.Drawing.Color.Black;
            this.btnShowAlarm.UseVisualStyleBackColor = false;
            this.btnShowAlarm.Click += new System.EventHandler(this.btnShowAlarm_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 4);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.btnEmergency, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnAlarmReset, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 70);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(297, 40);
            this.tableLayoutPanel2.TabIndex = 10;
            // 
            // btnEmergency
            // 
            this.btnEmergency.BackColor = System.Drawing.Color.Silver;
            this.btnEmergency.BackgroundColor = System.Drawing.Color.Silver;
            this.btnEmergency.BorderColor = System.Drawing.Color.DimGray;
            this.btnEmergency.BorderRadius = 0;
            this.btnEmergency.BorderSize = 2;
            this.btnEmergency.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmergency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmergency.FbOffColor = System.Drawing.Color.Silver;
            this.btnEmergency.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnEmergency.FlatAppearance.BorderColor = System.Drawing.SystemColors.Control;
            this.btnEmergency.FlatAppearance.BorderSize = 0;
            this.btnEmergency.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.btnEmergency.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.btnEmergency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmergency.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnEmergency.ForeColor = System.Drawing.Color.Black;
            this.btnEmergency.ImageIndex = 0;
            this.btnEmergency.Location = new System.Drawing.Point(3, 3);
            this.btnEmergency.Name = "btnEmergency";
            this.btnEmergency.Size = new System.Drawing.Size(142, 34);
            this.btnEmergency.TabIndex = 1;
            this.btnEmergency.Text = "EmergencyStop";
            this.btnEmergency.TextColor = System.Drawing.Color.Black;
            this.btnEmergency.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEmergency.UseVisualStyleBackColor = false;
            this.btnEmergency.Click += new System.EventHandler(this.btnEmergency_Click);
            // 
            // btnAlarmReset
            // 
            this.btnAlarmReset.BackColor = System.Drawing.Color.Silver;
            this.btnAlarmReset.BackgroundColor = System.Drawing.Color.Silver;
            this.btnAlarmReset.BorderColor = System.Drawing.Color.DimGray;
            this.btnAlarmReset.BorderRadius = 0;
            this.btnAlarmReset.BorderSize = 2;
            this.btnAlarmReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlarmReset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAlarmReset.FbOffColor = System.Drawing.Color.Silver;
            this.btnAlarmReset.FbOnColor = System.Drawing.Color.Silver;
            this.btnAlarmReset.FlatAppearance.BorderSize = 0;
            this.btnAlarmReset.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnAlarmReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlarmReset.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAlarmReset.ForeColor = System.Drawing.Color.Black;
            this.btnAlarmReset.ImageIndex = 7;
            this.btnAlarmReset.Location = new System.Drawing.Point(151, 3);
            this.btnAlarmReset.Name = "btnAlarmReset";
            this.btnAlarmReset.Size = new System.Drawing.Size(143, 34);
            this.btnAlarmReset.TabIndex = 1;
            this.btnAlarmReset.Text = "Alarm Reset";
            this.btnAlarmReset.TextColor = System.Drawing.Color.Black;
            this.btnAlarmReset.UseVisualStyleBackColor = false;
            this.btnAlarmReset.Click += new System.EventHandler(this.btnAlarmReset_Click);
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewTextBoxColumn1.HeaderText = "Range(kPa)";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 90;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "SMC1";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.HeaderText = "SMC2";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.HeaderText = "SMC3";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn5.HeaderText = "SMC3";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // imgEmgChecks
            // 
            this.imgEmgChecks.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgEmgChecks.ImageStream")));
            this.imgEmgChecks.TransparentColor = System.Drawing.Color.Transparent;
            this.imgEmgChecks.Images.SetKeyName(0, "estop_off.png");
            this.imgEmgChecks.Images.SetKeyName(1, "estop_on.png");
            // 
            // timerInputView
            // 
            this.timerInputView.Interval = 50;
            this.timerInputView.Tick += new System.EventHandler(this.timerInputView_Tick);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.togSideGuide, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.togPush, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.btnTrayDown, 2, 3);
            this.tableLayoutPanel3.Controls.Add(this.togGuideUpDown, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.btnTrayUp, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.btnJogHome, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.panel1, 0, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 150);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 4;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 61F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(297, 213);
            this.tableLayoutPanel3.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel3.SetColumnSpan(this.label1, 3);
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(297, 30);
            this.label1.TabIndex = 18;
            this.label1.Text = "Tray Control";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.DoubleClick += new System.EventHandler(this.label1_DoubleClick);
            // 
            // togSideGuide
            // 
            this.togSideGuide.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togSideGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togSideGuide.FbOffColor = System.Drawing.Color.Silver;
            this.togSideGuide.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togSideGuide.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.togSideGuide.ForeColor = System.Drawing.Color.Black;
            this.togSideGuide.ImageIndex = 0;
            this.togSideGuide.ImageList = this.imgPlcControl;
            this.togSideGuide.Location = new System.Drawing.Point(3, 33);
            this.togSideGuide.MinimumSize = new System.Drawing.Size(45, 22);
            this.togSideGuide.Name = "togSideGuide";
            this.togSideGuide.OffBackColor = System.Drawing.Color.Silver;
            this.togSideGuide.OffText = "Side Guide 1, 2 BWD";
            this.togSideGuide.OffToggleColor = System.Drawing.Color.DimGray;
            this.togSideGuide.OnBackColor = System.Drawing.Color.Silver;
            this.togSideGuide.OnText = "Side Guide 1, 2 FWD";
            this.togSideGuide.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togSideGuide.Size = new System.Drawing.Size(93, 55);
            this.togSideGuide.TabIndex = 0;
            this.togSideGuide.ThinButton = true;
            this.togSideGuide.UseRound = false;
            this.togSideGuide.UseText = true;
            this.togSideGuide.UseVisualStyleBackColor = true;
            this.togSideGuide.CheckedChanged += new System.EventHandler(this.togSideGuide_CheckedChanged);
            // 
            // togPush
            // 
            this.togPush.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togPush.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togPush.FbOffColor = System.Drawing.Color.Silver;
            this.togPush.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togPush.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.togPush.ForeColor = System.Drawing.Color.Black;
            this.togPush.ImageIndex = 1;
            this.togPush.ImageList = this.imgPlcControl;
            this.togPush.Location = new System.Drawing.Point(201, 33);
            this.togPush.MinimumSize = new System.Drawing.Size(45, 22);
            this.togPush.Name = "togPush";
            this.togPush.OffBackColor = System.Drawing.Color.Silver;
            this.togPush.OffText = "Push BWD";
            this.togPush.OffToggleColor = System.Drawing.Color.DimGray;
            this.togPush.OnBackColor = System.Drawing.Color.Silver;
            this.togPush.OnText = "Push FWD";
            this.togPush.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togPush.Size = new System.Drawing.Size(93, 55);
            this.togPush.TabIndex = 0;
            this.togPush.ThinButton = true;
            this.togPush.UseRound = false;
            this.togPush.UseText = true;
            this.togPush.UseVisualStyleBackColor = true;
            this.togPush.CheckedChanged += new System.EventHandler(this.togPush_CheckedChanged);
            // 
            // btnTrayDown
            // 
            this.btnTrayDown.BackColor = System.Drawing.Color.Silver;
            this.btnTrayDown.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayDown.BorderColor = System.Drawing.Color.DimGray;
            this.btnTrayDown.BorderRadius = 0;
            this.btnTrayDown.BorderSize = 2;
            this.btnTrayDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayDown.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayDown.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayDown.FlatAppearance.BorderSize = 0;
            this.btnTrayDown.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayDown.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayDown.ForeColor = System.Drawing.Color.Black;
            this.btnTrayDown.ImageIndex = 3;
            this.btnTrayDown.ImageList = this.imgPlcControl;
            this.btnTrayDown.Location = new System.Drawing.Point(201, 136);
            this.btnTrayDown.Name = "btnTrayDown";
            this.btnTrayDown.Size = new System.Drawing.Size(93, 74);
            this.btnTrayDown.TabIndex = 1;
            this.btnTrayDown.TextColor = System.Drawing.Color.Black;
            this.btnTrayDown.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrayDown.UseVisualStyleBackColor = false;
            this.btnTrayDown.Click += new System.EventHandler(this.btnTrayDown_Click);
            this.btnTrayDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnTrayDown_MouseDown);
            this.btnTrayDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnTrayDown_MouseUp);
            // 
            // togGuideUpDown
            // 
            this.togGuideUpDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togGuideUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togGuideUpDown.FbOffColor = System.Drawing.Color.Silver;
            this.togGuideUpDown.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togGuideUpDown.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.togGuideUpDown.ForeColor = System.Drawing.Color.Black;
            this.togGuideUpDown.Image = global::Monitor.Properties.Resources.updown;
            this.togGuideUpDown.Location = new System.Drawing.Point(102, 33);
            this.togGuideUpDown.MinimumSize = new System.Drawing.Size(45, 22);
            this.togGuideUpDown.Name = "togGuideUpDown";
            this.togGuideUpDown.OffBackColor = System.Drawing.Color.Silver;
            this.togGuideUpDown.OffText = "Guide Down";
            this.togGuideUpDown.OffToggleColor = System.Drawing.Color.DimGray;
            this.togGuideUpDown.OnBackColor = System.Drawing.Color.Silver;
            this.togGuideUpDown.OnText = "Guide Up";
            this.togGuideUpDown.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togGuideUpDown.Size = new System.Drawing.Size(93, 55);
            this.togGuideUpDown.TabIndex = 0;
            this.togGuideUpDown.ThinButton = true;
            this.togGuideUpDown.UseRound = false;
            this.togGuideUpDown.UseText = true;
            this.togGuideUpDown.UseVisualStyleBackColor = true;
            this.togGuideUpDown.CheckedChanged += new System.EventHandler(this.togGuideUpDown_CheckedChanged);
            // 
            // btnTrayUp
            // 
            this.btnTrayUp.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUp.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUp.BorderColor = System.Drawing.Color.DimGray;
            this.btnTrayUp.BorderRadius = 0;
            this.btnTrayUp.BorderSize = 2;
            this.btnTrayUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUp.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUp.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUp.FlatAppearance.BorderSize = 0;
            this.btnTrayUp.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUp.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUp.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUp.ImageIndex = 11;
            this.btnTrayUp.ImageList = this.imgPlcControl;
            this.btnTrayUp.Location = new System.Drawing.Point(3, 136);
            this.btnTrayUp.Name = "btnTrayUp";
            this.btnTrayUp.Size = new System.Drawing.Size(93, 74);
            this.btnTrayUp.TabIndex = 1;
            this.btnTrayUp.TextColor = System.Drawing.Color.Black;
            this.btnTrayUp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrayUp.UseVisualStyleBackColor = false;
            this.btnTrayUp.Click += new System.EventHandler(this.btnTrayUp_Click);
            this.btnTrayUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnTrayUp_MouseDown);
            this.btnTrayUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnTrayUp_MouseUp);
            // 
            // btnJogHome
            // 
            this.btnJogHome.BackColor = System.Drawing.Color.Silver;
            this.btnJogHome.BackgroundColor = System.Drawing.Color.Silver;
            this.btnJogHome.BorderColor = System.Drawing.Color.DimGray;
            this.btnJogHome.BorderRadius = 0;
            this.btnJogHome.BorderSize = 2;
            this.btnJogHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJogHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnJogHome.FbOffColor = System.Drawing.Color.Silver;
            this.btnJogHome.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnJogHome.FlatAppearance.BorderSize = 0;
            this.btnJogHome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnJogHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJogHome.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogHome.ForeColor = System.Drawing.Color.Black;
            this.btnJogHome.ImageIndex = 4;
            this.btnJogHome.ImageList = this.imgPlcControl;
            this.btnJogHome.Location = new System.Drawing.Point(102, 136);
            this.btnJogHome.Name = "btnJogHome";
            this.btnJogHome.Size = new System.Drawing.Size(93, 74);
            this.btnJogHome.TabIndex = 1;
            this.btnJogHome.TextColor = System.Drawing.Color.Black;
            this.btnJogHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnJogHome.UseVisualStyleBackColor = false;
            this.btnJogHome.Click += new System.EventHandler(this.btnJogHome_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel3.SetColumnSpan(this.panel1, 4);
            this.panel1.Controls.Add(this.togJogEnable);
            this.panel1.Controls.Add(this.bcLabel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.panel1.Location = new System.Drawing.Point(0, 91);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(297, 42);
            this.panel1.TabIndex = 2;
            // 
            // togJogEnable
            // 
            this.togJogEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togJogEnable.FbOffColor = System.Drawing.Color.Silver;
            this.togJogEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togJogEnable.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togJogEnable.Location = new System.Drawing.Point(7, 4);
            this.togJogEnable.MinimumSize = new System.Drawing.Size(45, 22);
            this.togJogEnable.Name = "togJogEnable";
            this.togJogEnable.OffBackColor = System.Drawing.Color.Gray;
            this.togJogEnable.OffText = "  Drive Disable";
            this.togJogEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togJogEnable.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togJogEnable.OnText = "  Drive Enable";
            this.togJogEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togJogEnable.Size = new System.Drawing.Size(50, 32);
            this.togJogEnable.TabIndex = 0;
            this.togJogEnable.ThinButton = false;
            this.togJogEnable.UseRound = true;
            this.togJogEnable.UseText = false;
            this.togJogEnable.UseVisualStyleBackColor = true;
            this.togJogEnable.CheckedChanged += new System.EventHandler(this.togJogEnable_CheckedChanged);
            // 
            // bcLabel2
            // 
            this.bcLabel2.BackColor = System.Drawing.Color.White;
            this.bcLabel2.BackgroundColor = System.Drawing.Color.White;
            this.bcLabel2.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel2.BorderRadius = 5;
            this.bcLabel2.BorderSize = 0;
            this.bcLabel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel2.ForeColor = System.Drawing.Color.Black;
            this.bcLabel2.Location = new System.Drawing.Point(58, 3);
            this.bcLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel2.Name = "bcLabel2";
            this.bcLabel2.Size = new System.Drawing.Size(137, 32);
            this.bcLabel2.TabIndex = 2;
            this.bcLabel2.Text = "JOG Control Enable";
            this.bcLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bcLabel2.TextColor = System.Drawing.Color.Black;
            // 
            // tableLayoutPanelBase
            // 
            this.tableLayoutPanelBase.ColumnCount = 1;
            this.tableLayoutPanelBase.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelBase.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanelBase.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanelBase.Controls.Add(this.tableLayoutPanel4, 0, 4);
            this.tableLayoutPanelBase.Controls.Add(this.tableLayoutPanel5, 0, 3);
            this.tableLayoutPanelBase.Controls.Add(this.tableLayoutPanel7, 0, 2);
            this.tableLayoutPanelBase.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanelBase.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelBase.Name = "tableLayoutPanelBase";
            this.tableLayoutPanelBase.RowCount = 5;
            this.tableLayoutPanelBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanelBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 213F));
            this.tableLayoutPanelBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tableLayoutPanelBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableLayoutPanelBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelBase.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelBase.Size = new System.Drawing.Size(297, 686);
            this.tableLayoutPanelBase.TabIndex = 17;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.togFan, 2, 1);
            this.tableLayoutPanel4.Controls.Add(this.togDoorlock1, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.togDoorlock2, 1, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 593);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(297, 93);
            this.tableLayoutPanel4.TabIndex = 19;
            this.tableLayoutPanel4.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel4.SetColumnSpan(this.label2, 3);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(291, 24);
            this.label2.TabIndex = 18;
            this.label2.Text = "Door && Fan Control";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // togFan
            // 
            this.togFan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togFan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togFan.FbOffColor = System.Drawing.Color.Silver;
            this.togFan.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togFan.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.togFan.ForeColor = System.Drawing.Color.Black;
            this.togFan.Image = global::Monitor.Properties.Resources.vacuum;
            this.togFan.Location = new System.Drawing.Point(201, 33);
            this.togFan.MinimumSize = new System.Drawing.Size(45, 22);
            this.togFan.Name = "togFan";
            this.togFan.OffBackColor = System.Drawing.Color.Silver;
            this.togFan.OffText = "Fan Off";
            this.togFan.OffToggleColor = System.Drawing.Color.DimGray;
            this.togFan.OnBackColor = System.Drawing.Color.Silver;
            this.togFan.OnText = "Fan On";
            this.togFan.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togFan.Size = new System.Drawing.Size(93, 57);
            this.togFan.TabIndex = 1;
            this.togFan.ThinButton = true;
            this.togFan.UseRound = false;
            this.togFan.UseText = true;
            this.togFan.UseVisualStyleBackColor = true;
            // 
            // togDoorlock1
            // 
            this.togDoorlock1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDoorlock1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDoorlock1.FbOffColor = System.Drawing.Color.Silver;
            this.togDoorlock1.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDoorlock1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.togDoorlock1.ForeColor = System.Drawing.Color.Black;
            this.togDoorlock1.Image = global::Monitor.Properties.Resources.door_center;
            this.togDoorlock1.Location = new System.Drawing.Point(3, 33);
            this.togDoorlock1.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDoorlock1.Name = "togDoorlock1";
            this.togDoorlock1.OffBackColor = System.Drawing.Color.Silver;
            this.togDoorlock1.OffText = "Doorlock1 Lock";
            this.togDoorlock1.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDoorlock1.OnBackColor = System.Drawing.Color.Silver;
            this.togDoorlock1.OnText = "Doorlock1 Unlock";
            this.togDoorlock1.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDoorlock1.Size = new System.Drawing.Size(93, 57);
            this.togDoorlock1.TabIndex = 0;
            this.togDoorlock1.ThinButton = true;
            this.togDoorlock1.UseRound = false;
            this.togDoorlock1.UseText = true;
            this.togDoorlock1.UseVisualStyleBackColor = true;
            // 
            // togDoorlock2
            // 
            this.togDoorlock2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDoorlock2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDoorlock2.FbOffColor = System.Drawing.Color.Silver;
            this.togDoorlock2.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDoorlock2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.togDoorlock2.ForeColor = System.Drawing.Color.Black;
            this.togDoorlock2.Image = global::Monitor.Properties.Resources.door_center;
            this.togDoorlock2.Location = new System.Drawing.Point(102, 33);
            this.togDoorlock2.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDoorlock2.Name = "togDoorlock2";
            this.togDoorlock2.OffBackColor = System.Drawing.Color.Silver;
            this.togDoorlock2.OffText = "Doorlock2 Lock";
            this.togDoorlock2.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDoorlock2.OnBackColor = System.Drawing.Color.Silver;
            this.togDoorlock2.OnText = "Doorlock2 Unlock";
            this.togDoorlock2.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDoorlock2.Size = new System.Drawing.Size(93, 57);
            this.togDoorlock2.TabIndex = 0;
            this.togDoorlock2.ThinButton = true;
            this.togDoorlock2.UseRound = false;
            this.togDoorlock2.UseText = true;
            this.togDoorlock2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 234F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.96507F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.03493F));
            this.tableLayoutPanel5.Controls.Add(this.bcLabel3, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.txtTickCheckInterval, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.bcLabel6, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnJigSet, 2, 2);
            this.tableLayoutPanel5.Controls.Add(this.lblTickUpLimit, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.txtTrayUpTick, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.cbTickControlEnable, 1, 1);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 477);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 4;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(297, 116);
            this.tableLayoutPanel5.TabIndex = 17;
            this.tableLayoutPanel5.Visible = false;
            // 
            // bcLabel3
            // 
            this.bcLabel3.BackColor = System.Drawing.Color.White;
            this.bcLabel3.BackgroundColor = System.Drawing.Color.White;
            this.bcLabel3.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel3.BorderRadius = 1;
            this.bcLabel3.BorderSize = 0;
            this.bcLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bcLabel3.ForeColor = System.Drawing.Color.Black;
            this.bcLabel3.Location = new System.Drawing.Point(3, 33);
            this.bcLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel3.Name = "bcLabel3";
            this.bcLabel3.Size = new System.Drawing.Size(228, 22);
            this.bcLabel3.TabIndex = 21;
            this.bcLabel3.Text = "Tick Control Enable";
            this.bcLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel3.TextColor = System.Drawing.Color.Black;
            // 
            // txtTickCheckInterval
            // 
            this.txtTickCheckInterval.BackColor = System.Drawing.SystemColors.Window;
            this.txtTickCheckInterval.BorderColor = System.Drawing.Color.LightSeaGreen;
            this.txtTickCheckInterval.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtTickCheckInterval.BorderRadius = 0;
            this.txtTickCheckInterval.BorderSize = 1;
            this.txtTickCheckInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTickCheckInterval.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtTickCheckInterval.ForeColor = System.Drawing.Color.DimGray;
            this.txtTickCheckInterval.Location = new System.Drawing.Point(234, 86);
            this.txtTickCheckInterval.Margin = new System.Windows.Forms.Padding(0);
            this.txtTickCheckInterval.Multiline = false;
            this.txtTickCheckInterval.Name = "txtTickCheckInterval";
            this.txtTickCheckInterval.Padding = new System.Windows.Forms.Padding(4);
            this.txtTickCheckInterval.PasswordChar = false;
            this.txtTickCheckInterval.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtTickCheckInterval.PlaceholderText = "8";
            this.txtTickCheckInterval.Size = new System.Drawing.Size(32, 22);
            this.txtTickCheckInterval.TabIndex = 20;
            this.txtTickCheckInterval.Texts = "8";
            this.txtTickCheckInterval.UnderlinedStyle = false;
            this.txtTickCheckInterval.Visible = false;
            // 
            // bcLabel6
            // 
            this.bcLabel6.BackColor = System.Drawing.Color.White;
            this.bcLabel6.BackgroundColor = System.Drawing.Color.White;
            this.bcLabel6.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel6.BorderRadius = 1;
            this.bcLabel6.BorderSize = 0;
            this.bcLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel6.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bcLabel6.ForeColor = System.Drawing.Color.Black;
            this.bcLabel6.Location = new System.Drawing.Point(3, 89);
            this.bcLabel6.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel6.Name = "bcLabel6";
            this.bcLabel6.Size = new System.Drawing.Size(228, 24);
            this.bcLabel6.TabIndex = 19;
            this.bcLabel6.Text = "Tick Check Interval(ms)";
            this.bcLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel6.TextColor = System.Drawing.Color.Black;
            this.bcLabel6.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel5.SetColumnSpan(this.label4, 3);
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(291, 24);
            this.label4.TabIndex = 18;
            this.label4.Text = "Jig Control";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnJigSet
            // 
            this.btnJigSet.BackColor = System.Drawing.Color.Silver;
            this.btnJigSet.BackgroundColor = System.Drawing.Color.Silver;
            this.btnJigSet.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnJigSet.BorderRadius = 10;
            this.btnJigSet.BorderSize = 0;
            this.btnJigSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnJigSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnJigSet.FbOffColor = System.Drawing.Color.Silver;
            this.btnJigSet.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnJigSet.FlatAppearance.BorderSize = 0;
            this.btnJigSet.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnJigSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnJigSet.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnJigSet.ForeColor = System.Drawing.Color.Black;
            this.btnJigSet.Location = new System.Drawing.Point(269, 61);
            this.btnJigSet.Name = "btnJigSet";
            this.btnJigSet.Size = new System.Drawing.Size(25, 22);
            this.btnJigSet.TabIndex = 6;
            this.btnJigSet.Text = "Set";
            this.btnJigSet.TextColor = System.Drawing.Color.Black;
            this.btnJigSet.UseVisualStyleBackColor = false;
            this.btnJigSet.Click += new System.EventHandler(this.btnJigSet_Click);
            // 
            // lblTickUpLimit
            // 
            this.lblTickUpLimit.BackColor = System.Drawing.Color.White;
            this.lblTickUpLimit.BackgroundColor = System.Drawing.Color.White;
            this.lblTickUpLimit.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.lblTickUpLimit.BorderRadius = 1;
            this.lblTickUpLimit.BorderSize = 0;
            this.lblTickUpLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTickUpLimit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTickUpLimit.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTickUpLimit.ForeColor = System.Drawing.Color.Black;
            this.lblTickUpLimit.Location = new System.Drawing.Point(3, 61);
            this.lblTickUpLimit.Margin = new System.Windows.Forms.Padding(3);
            this.lblTickUpLimit.Name = "lblTickUpLimit";
            this.lblTickUpLimit.Size = new System.Drawing.Size(228, 22);
            this.lblTickUpLimit.TabIndex = 3;
            this.lblTickUpLimit.Text = "Tray Up Tick Limit Count";
            this.lblTickUpLimit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTickUpLimit.TextColor = System.Drawing.Color.Black;
            // 
            // txtTrayUpTick
            // 
            this.txtTrayUpTick.BackColor = System.Drawing.SystemColors.Window;
            this.txtTrayUpTick.BorderColor = System.Drawing.Color.LightSeaGreen;
            this.txtTrayUpTick.BorderFocusColor = System.Drawing.Color.HotPink;
            this.txtTrayUpTick.BorderRadius = 0;
            this.txtTrayUpTick.BorderSize = 1;
            this.txtTrayUpTick.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpTick.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtTrayUpTick.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpTick.Location = new System.Drawing.Point(234, 58);
            this.txtTrayUpTick.Margin = new System.Windows.Forms.Padding(0);
            this.txtTrayUpTick.Multiline = false;
            this.txtTrayUpTick.Name = "txtTrayUpTick";
            this.txtTrayUpTick.Padding = new System.Windows.Forms.Padding(4);
            this.txtTrayUpTick.PasswordChar = false;
            this.txtTrayUpTick.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtTrayUpTick.PlaceholderText = "0";
            this.txtTrayUpTick.Size = new System.Drawing.Size(32, 22);
            this.txtTrayUpTick.TabIndex = 5;
            this.txtTrayUpTick.Texts = "";
            this.txtTrayUpTick.UnderlinedStyle = false;
            // 
            // cbTickControlEnable
            // 
            this.cbTickControlEnable.AutoSize = true;
            this.cbTickControlEnable.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbTickControlEnable.Checked = true;
            this.cbTickControlEnable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbTickControlEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbTickControlEnable.Location = new System.Drawing.Point(237, 33);
            this.cbTickControlEnable.Name = "cbTickControlEnable";
            this.cbTickControlEnable.Size = new System.Drawing.Size(26, 22);
            this.cbTickControlEnable.TabIndex = 22;
            this.cbTickControlEnable.UseVisualStyleBackColor = true;
            this.cbTickControlEnable.CheckedChanged += new System.EventHandler(this.cbTickControlEnable_CheckedChanged);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 3;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 234F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.96507F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.03493F));
            this.tableLayoutPanel7.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.labelCmdPos, 2, 3);
            this.tableLayoutPanel7.Controls.Add(this.labelCmdmm, 1, 3);
            this.tableLayoutPanel7.Controls.Add(this.bcLabel5, 0, 3);
            this.tableLayoutPanel7.Controls.Add(this.bcLabel10, 0, 2);
            this.tableLayoutPanel7.Controls.Add(this.labelActualmm, 1, 2);
            this.tableLayoutPanel7.Controls.Add(this.labelActualPos, 2, 2);
            this.tableLayoutPanel7.Controls.Add(this.bcLabelCurrentTickCount, 0, 1);
            this.tableLayoutPanel7.Controls.Add(this.labelCurrentTickCount, 1, 1);
            this.tableLayoutPanel7.Controls.Add(this.labelTestTickCount, 2, 1);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(0, 363);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 4;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(297, 114);
            this.tableLayoutPanel7.TabIndex = 18;
            this.tableLayoutPanel7.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel7.SetColumnSpan(this.label5, 3);
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(3, 3);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(291, 24);
            this.label5.TabIndex = 18;
            this.label5.Text = "Jig Data";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCmdPos
            // 
            this.labelCmdPos.AutoSize = true;
            this.labelCmdPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCmdPos.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelCmdPos.Location = new System.Drawing.Point(269, 89);
            this.labelCmdPos.Margin = new System.Windows.Forms.Padding(3);
            this.labelCmdPos.Name = "labelCmdPos";
            this.labelCmdPos.Size = new System.Drawing.Size(25, 22);
            this.labelCmdPos.TabIndex = 19;
            this.labelCmdPos.Text = "0";
            this.labelCmdPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelCmdPos.Visible = false;
            // 
            // labelCmdmm
            // 
            this.labelCmdmm.AutoSize = true;
            this.labelCmdmm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCmdmm.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelCmdmm.Location = new System.Drawing.Point(237, 89);
            this.labelCmdmm.Margin = new System.Windows.Forms.Padding(3);
            this.labelCmdmm.Name = "labelCmdmm";
            this.labelCmdmm.Size = new System.Drawing.Size(26, 22);
            this.labelCmdmm.TabIndex = 19;
            this.labelCmdmm.Text = "0";
            this.labelCmdmm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelCmdmm.Visible = false;
            // 
            // bcLabel5
            // 
            this.bcLabel5.BackColor = System.Drawing.Color.White;
            this.bcLabel5.BackgroundColor = System.Drawing.Color.White;
            this.bcLabel5.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel5.BorderRadius = 5;
            this.bcLabel5.BorderSize = 0;
            this.bcLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bcLabel5.ForeColor = System.Drawing.Color.Black;
            this.bcLabel5.Location = new System.Drawing.Point(3, 89);
            this.bcLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel5.Name = "bcLabel5";
            this.bcLabel5.Size = new System.Drawing.Size(228, 22);
            this.bcLabel5.TabIndex = 3;
            this.bcLabel5.Text = "Cmd Position(mm)";
            this.bcLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel5.TextColor = System.Drawing.Color.Black;
            this.bcLabel5.Visible = false;
            // 
            // bcLabel10
            // 
            this.bcLabel10.BackColor = System.Drawing.Color.White;
            this.bcLabel10.BackgroundColor = System.Drawing.Color.White;
            this.bcLabel10.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel10.BorderRadius = 5;
            this.bcLabel10.BorderSize = 0;
            this.bcLabel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel10.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bcLabel10.ForeColor = System.Drawing.Color.Black;
            this.bcLabel10.Location = new System.Drawing.Point(3, 61);
            this.bcLabel10.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel10.Name = "bcLabel10";
            this.bcLabel10.Size = new System.Drawing.Size(228, 22);
            this.bcLabel10.TabIndex = 3;
            this.bcLabel10.Text = "Position(mm)";
            this.bcLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel10.TextColor = System.Drawing.Color.Black;
            // 
            // labelActualmm
            // 
            this.labelActualmm.AutoSize = true;
            this.labelActualmm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelActualmm.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelActualmm.Location = new System.Drawing.Point(237, 61);
            this.labelActualmm.Margin = new System.Windows.Forms.Padding(3);
            this.labelActualmm.Name = "labelActualmm";
            this.labelActualmm.Size = new System.Drawing.Size(26, 22);
            this.labelActualmm.TabIndex = 19;
            this.labelActualmm.Text = "0";
            this.labelActualmm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelActualPos
            // 
            this.labelActualPos.AutoSize = true;
            this.labelActualPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelActualPos.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelActualPos.Location = new System.Drawing.Point(269, 61);
            this.labelActualPos.Margin = new System.Windows.Forms.Padding(3);
            this.labelActualPos.Name = "labelActualPos";
            this.labelActualPos.Size = new System.Drawing.Size(25, 22);
            this.labelActualPos.TabIndex = 19;
            this.labelActualPos.Text = "0";
            this.labelActualPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelActualPos.Visible = false;
            // 
            // bcLabelCurrentTickCount
            // 
            this.bcLabelCurrentTickCount.BackColor = System.Drawing.Color.White;
            this.bcLabelCurrentTickCount.BackgroundColor = System.Drawing.Color.White;
            this.bcLabelCurrentTickCount.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabelCurrentTickCount.BorderRadius = 4;
            this.bcLabelCurrentTickCount.BorderSize = 0;
            this.bcLabelCurrentTickCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabelCurrentTickCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabelCurrentTickCount.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.bcLabelCurrentTickCount.ForeColor = System.Drawing.Color.Black;
            this.bcLabelCurrentTickCount.Location = new System.Drawing.Point(3, 33);
            this.bcLabelCurrentTickCount.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabelCurrentTickCount.Name = "bcLabelCurrentTickCount";
            this.bcLabelCurrentTickCount.Size = new System.Drawing.Size(228, 22);
            this.bcLabelCurrentTickCount.TabIndex = 22;
            this.bcLabelCurrentTickCount.Text = "Current Tick Count";
            this.bcLabelCurrentTickCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabelCurrentTickCount.TextColor = System.Drawing.Color.Black;
            // 
            // labelCurrentTickCount
            // 
            this.labelCurrentTickCount.AutoSize = true;
            this.labelCurrentTickCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCurrentTickCount.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelCurrentTickCount.Location = new System.Drawing.Point(237, 33);
            this.labelCurrentTickCount.Margin = new System.Windows.Forms.Padding(3);
            this.labelCurrentTickCount.Name = "labelCurrentTickCount";
            this.labelCurrentTickCount.Size = new System.Drawing.Size(26, 22);
            this.labelCurrentTickCount.TabIndex = 23;
            this.labelCurrentTickCount.Text = "0";
            this.labelCurrentTickCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelTestTickCount
            // 
            this.labelTestTickCount.AutoSize = true;
            this.labelTestTickCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTestTickCount.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelTestTickCount.Location = new System.Drawing.Point(269, 33);
            this.labelTestTickCount.Margin = new System.Windows.Forms.Padding(3);
            this.labelTestTickCount.Name = "labelTestTickCount";
            this.labelTestTickCount.Size = new System.Drawing.Size(25, 22);
            this.labelTestTickCount.TabIndex = 24;
            this.labelTestTickCount.Text = "0";
            this.labelTestTickCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTestTickCount.Visible = false;
            // 
            // timerMotorOperate
            // 
            this.timerMotorOperate.Interval = 10;
            this.timerMotorOperate.Tick += new System.EventHandler(this.timerMotorOperate_Tick);
            // 
            // timerTickPositionCheck
            // 
            this.timerTickPositionCheck.Enabled = true;
            this.timerTickPositionCheck.Interval = 8;
            this.timerTickPositionCheck.Tick += new System.EventHandler(this.timerTickPositionCheck_Tick);
            // 
            // timerTickUIRenew
            // 
            this.timerTickUIRenew.Tick += new System.EventHandler(this.timerTickUIRenew_Tick);
            // 
            // timerAutoSeqQueue
            // 
            this.timerAutoSeqQueue.Enabled = true;
            this.timerAutoSeqQueue.Interval = 50;
            this.timerAutoSeqQueue.Tick += new System.EventHandler(this.timerAutoSeqQueue_Tick);
            // 
            // PrePlcControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.AutoScroll = true;
            this.Controls.Add(this.tableLayoutPanelBase);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "PrePlcControl";
            this.Size = new System.Drawing.Size(297, 688);
            this.Load += new System.EventHandler(this.PlcControl_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanelBase.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ImageList imgPlcControl;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ImageList imgEmgChecks;
        private System.Windows.Forms.Timer timerInputView;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        public BCCustomControls.BCControls.BCToggleButton togSideGuide;
        public BCCustomControls.BCControls.BCToggleButton togPush;
        public BCCustomControls.BCControls.BCButton btnTrayDown;
        public BCCustomControls.BCControls.BCToggleButton togGuideUpDown;
        public BCCustomControls.BCControls.BCButton btnTrayUp;
        public BCCustomControls.BCControls.BCButton btnJogHome;
        private System.Windows.Forms.Panel panel1;
        public BCCustomControls.BCControls.BCToggleButton togJogEnable;
        private BCCustomControls.BCControls.BCLabel bcLabel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelBase;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Label label5;
        private BCCustomControls.BCControls.BCLabel bcLabel5;
        private BCCustomControls.BCControls.BCLabel bcLabel10;
        private System.Windows.Forms.Label labelActualmm;
        private System.Windows.Forms.Label labelCmdmm;
        private System.Windows.Forms.Label labelActualPos;
        private System.Windows.Forms.Label labelCmdPos;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label2;
        public BCCustomControls.BCControls.BCToggleButton togFan;
        public BCCustomControls.BCControls.BCToggleButton togDoorlock1;
        public BCCustomControls.BCControls.BCToggleButton togDoorlock2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label4;
        public BCCustomControls.BCControls.BCButton btnJigSet;
        private BCCustomControls.BCControls.BCLabel lblTickUpLimit;
        public BCCustomControls.BCControls.BCTextBox txtTrayUpTick;
        private System.Windows.Forms.Timer timerMotorOperate;
        private System.Windows.Forms.Timer timerTickPositionCheck;
        public BCCustomControls.BCControls.BCTextBox txtTickCheckInterval;
        private BCCustomControls.BCControls.BCLabel bcLabel6;
        private System.Windows.Forms.Label labelCurrentTickCount;
        private BCCustomControls.BCControls.BCLabel bcLabelCurrentTickCount;
        private System.Windows.Forms.Timer timerTickUIRenew;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        public BCCustomControls.BCControls.BCToggleButton togHvPower;
        public BCCustomControls.BCControls.BCButton btnShowAlarm;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        public BCCustomControls.BCControls.BCButton btnEmergency;
        public BCCustomControls.BCControls.BCButton btnAlarmReset;
        private System.Windows.Forms.Panel panel2;
        public BCCustomControls.BCControls.BCToggleButton togChargeModuleMcOn;
        private BCCustomControls.BCControls.BCLabel bcLabel1;
        private System.Windows.Forms.Label labelTestTickCount;
        private System.Windows.Forms.Timer timerAutoSeqQueue;
        private BCCustomControls.BCControls.BCLabel bcLabel3;
        private System.Windows.Forms.CheckBox cbTickControlEnable;
    }
}
