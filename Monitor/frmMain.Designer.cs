
namespace Monitor
{
    partial class frmMain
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.timerSafetyCheck = new System.Windows.Forms.Timer(this.components);
            this.timerStatus = new System.Windows.Forms.Timer(this.components);
            this.PreTimerStatus = new System.Windows.Forms.Timer(this.components);
            this.timerBlinkLamp = new System.Windows.Forms.Timer(this.components);
            this.timerLogPeriod = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.lbGrade = new System.Windows.Forms.Label();
            this.labelLoginID = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.pbKR = new System.Windows.Forms.PictureBox();
            this.pbSE = new System.Windows.Forms.PictureBox();
            this.pbGB = new System.Windows.Forms.PictureBox();
            this.labelEN = new System.Windows.Forms.Label();
            this.labelKO = new System.Windows.Forms.Label();
            this.labelSV = new System.Windows.Forms.Label();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.lbStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbMESConn = new BCCustomControls.BCControls.BCLabel();
            this.lbFMSConn = new BCCustomControls.BCControls.BCLabel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.lbStartDate = new System.Windows.Forms.Label();
            this.lbVersion = new System.Windows.Forms.Label();
            this.lbBuildDate = new System.Windows.Forms.Label();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.lableSystemTime = new System.Windows.Forms.Label();
            this.lableSystemDate = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.labelLoginIDName = new System.Windows.Forms.Label();
            this.labelMode = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnLogout = new BCCustomControls.BCControls.BCButton();
            this.btnErrorLog = new BCCustomControls.BCControls.BCButton();
            this.btnManageEquipment = new BCCustomControls.BCControls.BCButton();
            this.btnRecipeEdit = new BCCustomControls.BCControls.BCButton();
            this.btnStageStatus = new BCCustomControls.BCControls.BCButton();
            this.btnSearchData = new BCCustomControls.BCControls.BCButton();
            this.btnSystem = new BCCustomControls.BCControls.BCButton();
            this.txtDebug = new System.Windows.Forms.TextBox();
            this.cmsDebug = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbKR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGB)).BeginInit();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.cmsDebug.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerSafetyCheck
            // 
            this.timerSafetyCheck.Tick += new System.EventHandler(this.timerSafetyCheck_Tick);
            // 
            // timerStatus
            // 
            this.timerStatus.Tick += new System.EventHandler(this.timerStatus_Tick);
            // 
            // PreTimerStatus
            // 
            this.PreTimerStatus.Tick += new System.EventHandler(this.PreTimerStatus_Tick);
            // 
            // timerBlinkLamp
            // 
            this.timerBlinkLamp.Interval = 500;
            this.timerBlinkLamp.Tick += new System.EventHandler(this.timerBlinkLamp_Tick);
            // 
            // timerLogPeriod
            // 
            this.timerLogPeriod.Interval = 3600000;
            this.timerLogPeriod.Tick += new System.EventHandler(this.timerLogPeriod_Tick);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 8;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.tableLayoutPanel3.Controls.Add(this.lbGrade, 6, 1);
            this.tableLayoutPanel3.Controls.Add(this.labelLoginID, 4, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel5, 7, 1);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel6, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel7, 7, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblMode, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.labelLoginIDName, 4, 1);
            this.tableLayoutPanel3.Controls.Add(this.labelMode, 3, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1505, 76);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // lbGrade
            // 
            this.lbGrade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbGrade.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGrade.Location = new System.Drawing.Point(1108, 41);
            this.lbGrade.Margin = new System.Windows.Forms.Padding(3);
            this.lbGrade.Name = "lbGrade";
            this.lbGrade.Size = new System.Drawing.Size(164, 32);
            this.lbGrade.TabIndex = 16;
            this.lbGrade.Text = "User(Grade)";
            this.lbGrade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbGrade.Visible = false;
            this.lbGrade.Click += new System.EventHandler(this.lbGrade_Click);
            // 
            // labelLoginID
            // 
            this.labelLoginID.AutoSize = true;
            this.labelLoginID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLoginID.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLoginID.Location = new System.Drawing.Point(773, 3);
            this.labelLoginID.Margin = new System.Windows.Forms.Padding(3);
            this.labelLoginID.Name = "labelLoginID";
            this.labelLoginID.Size = new System.Drawing.Size(144, 32);
            this.labelLoginID.TabIndex = 0;
            this.labelLoginID.Text = "User";
            this.labelLoginID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelLoginID.Visible = false;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::Monitor.Properties.Resources.Jastech_logo;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.tableLayoutPanel3.SetRowSpan(this.panel1, 2);
            this.panel1.Size = new System.Drawing.Size(220, 76);
            this.panel1.TabIndex = 2;
            this.panel1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseClick);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33332F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel4.Controls.Add(this.pbKR, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.pbSE, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.pbGB, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.labelEN, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.labelKO, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.labelSV, 2, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(420, 0);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel3.SetRowSpan(this.tableLayoutPanel4, 2);
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(200, 76);
            this.tableLayoutPanel4.TabIndex = 2;
            // 
            // pbKR
            // 
            this.pbKR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbKR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbKR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbKR.Image = global::Monitor.Properties.Resources.KR;
            this.pbKR.Location = new System.Drawing.Point(69, 3);
            this.pbKR.Name = "pbKR";
            this.pbKR.Size = new System.Drawing.Size(60, 43);
            this.pbKR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbKR.TabIndex = 0;
            this.pbKR.TabStop = false;
            this.pbKR.Visible = false;
            this.pbKR.Click += new System.EventHandler(this.pbGB_Click);
            // 
            // pbSE
            // 
            this.pbSE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbSE.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbSE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbSE.Image = global::Monitor.Properties.Resources.SE;
            this.pbSE.Location = new System.Drawing.Point(135, 3);
            this.pbSE.Name = "pbSE";
            this.pbSE.Size = new System.Drawing.Size(62, 43);
            this.pbSE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSE.TabIndex = 0;
            this.pbSE.TabStop = false;
            this.pbSE.Visible = false;
            this.pbSE.Click += new System.EventHandler(this.pbGB_Click);
            // 
            // pbGB
            // 
            this.pbGB.BackColor = System.Drawing.Color.White;
            this.pbGB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbGB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbGB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbGB.Image = global::Monitor.Properties.Resources.US;
            this.pbGB.Location = new System.Drawing.Point(3, 3);
            this.pbGB.Name = "pbGB";
            this.pbGB.Size = new System.Drawing.Size(60, 43);
            this.pbGB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbGB.TabIndex = 0;
            this.pbGB.TabStop = false;
            this.pbGB.Visible = false;
            this.pbGB.Click += new System.EventHandler(this.pbGB_Click);
            // 
            // labelEN
            // 
            this.labelEN.AutoSize = true;
            this.labelEN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelEN.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEN.Location = new System.Drawing.Point(5, 53);
            this.labelEN.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.labelEN.Name = "labelEN";
            this.labelEN.Size = new System.Drawing.Size(56, 19);
            this.labelEN.TabIndex = 1;
            this.labelEN.Text = "English";
            this.labelEN.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelEN.Visible = false;
            // 
            // labelKO
            // 
            this.labelKO.AutoSize = true;
            this.labelKO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelKO.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelKO.Location = new System.Drawing.Point(71, 53);
            this.labelKO.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.labelKO.Name = "labelKO";
            this.labelKO.Size = new System.Drawing.Size(56, 19);
            this.labelKO.TabIndex = 2;
            this.labelKO.Text = "한국어";
            this.labelKO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelKO.Visible = false;
            // 
            // labelSV
            // 
            this.labelSV.AutoSize = true;
            this.labelSV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSV.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSV.Location = new System.Drawing.Point(137, 53);
            this.labelSV.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.labelSV.Name = "labelSV";
            this.labelSV.Size = new System.Drawing.Size(58, 19);
            this.labelSV.TabIndex = 3;
            this.labelSV.Text = "Svenska";
            this.labelSV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelSV.Visible = false;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 4;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableLayoutPanel5.Controls.Add(this.lbStatus, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.label1, 3, 0);
            this.tableLayoutPanel5.Controls.Add(this.lbMESConn, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.lbFMSConn, 2, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(1275, 38);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(230, 38);
            this.tableLayoutPanel5.TabIndex = 14;
            // 
            // lbStatus
            // 
            this.lbStatus.AutoSize = true;
            this.lbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStatus.Location = new System.Drawing.Point(30, 3);
            this.lbStatus.Margin = new System.Windows.Forms.Padding(3);
            this.lbStatus.Name = "lbStatus";
            this.lbStatus.Size = new System.Drawing.Size(81, 32);
            this.lbStatus.TabIndex = 0;
            this.lbStatus.Text = "MES";
            this.lbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbStatus.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(144, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 32);
            this.label1.TabIndex = 11;
            this.label1.Text = "FMS";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Visible = false;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbMESConn
            // 
            this.lbMESConn.BackColor = System.Drawing.Color.Red;
            this.lbMESConn.BackgroundColor = System.Drawing.Color.Red;
            this.lbMESConn.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.lbMESConn.BorderRadius = 8;
            this.lbMESConn.BorderSize = 0;
            this.lbMESConn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbMESConn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbMESConn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMESConn.ForeColor = System.Drawing.Color.White;
            this.lbMESConn.Location = new System.Drawing.Point(3, 3);
            this.lbMESConn.Margin = new System.Windows.Forms.Padding(3);
            this.lbMESConn.Name = "lbMESConn";
            this.lbMESConn.Size = new System.Drawing.Size(21, 32);
            this.lbMESConn.TabIndex = 12;
            this.lbMESConn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbMESConn.TextColor = System.Drawing.Color.White;
            this.lbMESConn.Visible = false;
            // 
            // lbFMSConn
            // 
            this.lbFMSConn.BackColor = System.Drawing.Color.Red;
            this.lbFMSConn.BackgroundColor = System.Drawing.Color.Red;
            this.lbFMSConn.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.lbFMSConn.BorderRadius = 8;
            this.lbFMSConn.BorderSize = 0;
            this.lbFMSConn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbFMSConn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbFMSConn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFMSConn.ForeColor = System.Drawing.Color.White;
            this.lbFMSConn.Location = new System.Drawing.Point(117, 3);
            this.lbFMSConn.Margin = new System.Windows.Forms.Padding(3);
            this.lbFMSConn.Name = "lbFMSConn";
            this.lbFMSConn.Size = new System.Drawing.Size(21, 32);
            this.lbFMSConn.TabIndex = 13;
            this.lbFMSConn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbFMSConn.TextColor = System.Drawing.Color.White;
            this.lbFMSConn.Visible = false;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 1;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Controls.Add(this.lbStartDate, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.lbVersion, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.lbBuildDate, 0, 1);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(220, 0);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 3;
            this.tableLayoutPanel3.SetRowSpan(this.tableLayoutPanel6, 2);
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(200, 76);
            this.tableLayoutPanel6.TabIndex = 15;
            // 
            // lbStartDate
            // 
            this.lbStartDate.AutoSize = true;
            this.lbStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbStartDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStartDate.Location = new System.Drawing.Point(3, 55);
            this.lbStartDate.Margin = new System.Windows.Forms.Padding(3);
            this.lbStartDate.Name = "lbStartDate";
            this.lbStartDate.Size = new System.Drawing.Size(194, 18);
            this.lbStartDate.TabIndex = 14;
            this.lbStartDate.Text = "Start Date : 2022-11-00 00:00:00";
            this.lbStartDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbVersion
            // 
            this.lbVersion.AutoSize = true;
            this.lbVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbVersion.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVersion.Location = new System.Drawing.Point(3, 3);
            this.lbVersion.Margin = new System.Windows.Forms.Padding(3);
            this.lbVersion.Name = "lbVersion";
            this.lbVersion.Size = new System.Drawing.Size(194, 24);
            this.lbVersion.TabIndex = 12;
            this.lbVersion.Text = "Version 0.0.0";
            this.lbVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbBuildDate
            // 
            this.lbBuildDate.AutoSize = true;
            this.lbBuildDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbBuildDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBuildDate.Location = new System.Drawing.Point(3, 33);
            this.lbBuildDate.Margin = new System.Windows.Forms.Padding(3);
            this.lbBuildDate.Name = "lbBuildDate";
            this.lbBuildDate.Size = new System.Drawing.Size(194, 16);
            this.lbBuildDate.TabIndex = 13;
            this.lbBuildDate.Text = "Build Date : 2022-11-00 00:00:00";
            this.lbBuildDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbBuildDate.DoubleClick += new System.EventHandler(this.lbBuildDate_DoubleClick);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 2;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.08696F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.91304F));
            this.tableLayoutPanel7.Controls.Add(this.lableSystemTime, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.lableSystemDate, 0, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(1275, 0);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(230, 38);
            this.tableLayoutPanel7.TabIndex = 16;
            // 
            // lableSystemTime
            // 
            this.lableSystemTime.AutoSize = true;
            this.lableSystemTime.BackColor = System.Drawing.Color.Transparent;
            this.lableSystemTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lableSystemTime.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lableSystemTime.Location = new System.Drawing.Point(109, 3);
            this.lableSystemTime.Margin = new System.Windows.Forms.Padding(3);
            this.lableSystemTime.Name = "lableSystemTime";
            this.lableSystemTime.Size = new System.Drawing.Size(118, 32);
            this.lableSystemTime.TabIndex = 0;
            this.lableSystemTime.Text = "00:00";
            this.lableSystemTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lableSystemTime.Click += new System.EventHandler(this.lableSystemTime_Click);
            this.lableSystemTime.DoubleClick += new System.EventHandler(this.lableSystemTime_DoubleClick);
            // 
            // lableSystemDate
            // 
            this.lableSystemDate.AutoSize = true;
            this.lableSystemDate.BackColor = System.Drawing.Color.Transparent;
            this.lableSystemDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lableSystemDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lableSystemDate.Location = new System.Drawing.Point(3, 3);
            this.lableSystemDate.Margin = new System.Windows.Forms.Padding(3);
            this.lableSystemDate.Name = "lableSystemDate";
            this.lableSystemDate.Size = new System.Drawing.Size(100, 32);
            this.lableSystemDate.TabIndex = 0;
            this.lableSystemDate.Text = "2022-11-00";
            this.lableSystemDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lableSystemDate.Click += new System.EventHandler(this.lableSystemDate_Click);
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMode.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.Location = new System.Drawing.Point(625, 4);
            this.lblMode.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(140, 30);
            this.lblMode.TabIndex = 20;
            this.lblMode.Text = "Mode:";
            this.lblMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMode.Visible = false;
            // 
            // labelLoginIDName
            // 
            this.labelLoginIDName.AutoSize = true;
            this.labelLoginIDName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelLoginIDName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLoginIDName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLoginIDName.Location = new System.Drawing.Point(773, 41);
            this.labelLoginIDName.Margin = new System.Windows.Forms.Padding(3);
            this.labelLoginIDName.Name = "labelLoginIDName";
            this.labelLoginIDName.Size = new System.Drawing.Size(144, 32);
            this.labelLoginIDName.TabIndex = 0;
            this.labelLoginIDName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelLoginIDName.Visible = false;
            // 
            // labelMode
            // 
            this.labelMode.AutoSize = true;
            this.labelMode.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelMode.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMode.Location = new System.Drawing.Point(625, 42);
            this.labelMode.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.labelMode.Name = "labelMode";
            this.labelMode.Size = new System.Drawing.Size(140, 30);
            this.labelMode.TabIndex = 19;
            this.labelMode.Text = "MAINT";
            this.labelMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelMode.Visible = false;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 9;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.8426966F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 0.8426966F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.04494F));
            this.tableLayoutPanel2.Controls.Add(this.btnLogout, 8, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnErrorLog, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnManageEquipment, 6, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnRecipeEdit, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnStageStatus, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnSearchData, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnSystem, 5, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 85);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1505, 38);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnLogout.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnLogout.BorderColor = System.Drawing.Color.Transparent;
            this.btnLogout.BorderRadius = 18;
            this.btnLogout.BorderSize = 1;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogout.FbOffColor = System.Drawing.Color.Silver;
            this.btnLogout.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1293, 3);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(209, 32);
            this.btnLogout.TabIndex = 14;
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextColor = System.Drawing.Color.White;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnErrorLog
            // 
            this.btnErrorLog.BackColor = System.Drawing.Color.White;
            this.btnErrorLog.BackgroundColor = System.Drawing.Color.White;
            this.btnErrorLog.BorderColor = System.Drawing.Color.Transparent;
            this.btnErrorLog.BorderRadius = 35;
            this.btnErrorLog.BorderSize = 1;
            this.btnErrorLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnErrorLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnErrorLog.FbOffColor = System.Drawing.Color.Silver;
            this.btnErrorLog.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnErrorLog.FlatAppearance.BorderSize = 0;
            this.btnErrorLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnErrorLog.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnErrorLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnErrorLog.Location = new System.Drawing.Point(650, 4);
            this.btnErrorLog.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnErrorLog.Name = "btnErrorLog";
            this.btnErrorLog.Size = new System.Drawing.Size(201, 30);
            this.btnErrorLog.TabIndex = 11;
            this.btnErrorLog.Text = "Error Log";
            this.btnErrorLog.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnErrorLog.UseVisualStyleBackColor = false;
            this.btnErrorLog.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnManageEquipment
            // 
            this.btnManageEquipment.BackColor = System.Drawing.Color.White;
            this.btnManageEquipment.BackgroundColor = System.Drawing.Color.White;
            this.btnManageEquipment.BorderColor = System.Drawing.Color.Transparent;
            this.btnManageEquipment.BorderRadius = 30;
            this.btnManageEquipment.BorderSize = 1;
            this.btnManageEquipment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnManageEquipment.FbOffColor = System.Drawing.Color.Silver;
            this.btnManageEquipment.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnManageEquipment.FlatAppearance.BorderSize = 0;
            this.btnManageEquipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageEquipment.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageEquipment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnManageEquipment.Location = new System.Drawing.Point(1072, 4);
            this.btnManageEquipment.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnManageEquipment.Name = "btnManageEquipment";
            this.btnManageEquipment.Size = new System.Drawing.Size(201, 30);
            this.btnManageEquipment.TabIndex = 12;
            this.btnManageEquipment.Text = "Manage Equipment";
            this.btnManageEquipment.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnManageEquipment.UseVisualStyleBackColor = false;
            this.btnManageEquipment.Visible = false;
            this.btnManageEquipment.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnRecipeEdit
            // 
            this.btnRecipeEdit.BackColor = System.Drawing.Color.White;
            this.btnRecipeEdit.BackgroundColor = System.Drawing.Color.White;
            this.btnRecipeEdit.BorderColor = System.Drawing.Color.Transparent;
            this.btnRecipeEdit.BorderRadius = 35;
            this.btnRecipeEdit.BorderSize = 1;
            this.btnRecipeEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecipeEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRecipeEdit.FbOffColor = System.Drawing.Color.Silver;
            this.btnRecipeEdit.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnRecipeEdit.FlatAppearance.BorderSize = 0;
            this.btnRecipeEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecipeEdit.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecipeEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnRecipeEdit.Location = new System.Drawing.Point(439, 4);
            this.btnRecipeEdit.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnRecipeEdit.Name = "btnRecipeEdit";
            this.btnRecipeEdit.Size = new System.Drawing.Size(201, 30);
            this.btnRecipeEdit.TabIndex = 10;
            this.btnRecipeEdit.Text = "Recipe Edit";
            this.btnRecipeEdit.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnRecipeEdit.UseVisualStyleBackColor = false;
            this.btnRecipeEdit.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnStageStatus
            // 
            this.btnStageStatus.BackColor = System.Drawing.Color.White;
            this.btnStageStatus.BackgroundColor = System.Drawing.Color.White;
            this.btnStageStatus.BorderColor = System.Drawing.Color.Transparent;
            this.btnStageStatus.BorderRadius = 35;
            this.btnStageStatus.BorderSize = 1;
            this.btnStageStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStageStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStageStatus.FbOffColor = System.Drawing.Color.Silver;
            this.btnStageStatus.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnStageStatus.FlatAppearance.BorderSize = 0;
            this.btnStageStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStageStatus.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStageStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnStageStatus.Location = new System.Drawing.Point(17, 4);
            this.btnStageStatus.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnStageStatus.Name = "btnStageStatus";
            this.btnStageStatus.Size = new System.Drawing.Size(201, 30);
            this.btnStageStatus.TabIndex = 8;
            this.btnStageStatus.Text = "Stage Status";
            this.btnStageStatus.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnStageStatus.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStageStatus.UseVisualStyleBackColor = false;
            this.btnStageStatus.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnSearchData
            // 
            this.btnSearchData.BackColor = System.Drawing.Color.White;
            this.btnSearchData.BackgroundColor = System.Drawing.Color.White;
            this.btnSearchData.BorderColor = System.Drawing.Color.Transparent;
            this.btnSearchData.BorderRadius = 35;
            this.btnSearchData.BorderSize = 1;
            this.btnSearchData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearchData.FbOffColor = System.Drawing.Color.Silver;
            this.btnSearchData.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnSearchData.FlatAppearance.BorderSize = 0;
            this.btnSearchData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchData.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnSearchData.Location = new System.Drawing.Point(228, 4);
            this.btnSearchData.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSearchData.Name = "btnSearchData";
            this.btnSearchData.Size = new System.Drawing.Size(201, 30);
            this.btnSearchData.TabIndex = 9;
            this.btnSearchData.Text = "Search Data";
            this.btnSearchData.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnSearchData.UseVisualStyleBackColor = false;
            this.btnSearchData.Click += new System.EventHandler(this.Menu_Click);
            // 
            // btnSystem
            // 
            this.btnSystem.BackColor = System.Drawing.Color.White;
            this.btnSystem.BackgroundColor = System.Drawing.Color.White;
            this.btnSystem.BorderColor = System.Drawing.Color.Transparent;
            this.btnSystem.BorderRadius = 35;
            this.btnSystem.BorderSize = 1;
            this.btnSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSystem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSystem.FbOffColor = System.Drawing.Color.Silver;
            this.btnSystem.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnSystem.FlatAppearance.BorderSize = 0;
            this.btnSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSystem.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnSystem.Location = new System.Drawing.Point(861, 4);
            this.btnSystem.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSystem.Name = "btnSystem";
            this.btnSystem.Size = new System.Drawing.Size(201, 30);
            this.btnSystem.TabIndex = 13;
            this.btnSystem.Text = "System Setting";
            this.btnSystem.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(41)))), ((int)(((byte)(41)))));
            this.btnSystem.UseVisualStyleBackColor = false;
            this.btnSystem.Click += new System.EventHandler(this.Menu_Click);
            // 
            // txtDebug
            // 
            this.txtDebug.ContextMenuStrip = this.cmsDebug;
            this.txtDebug.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDebug.Location = new System.Drawing.Point(3, 628);
            this.txtDebug.Multiline = true;
            this.txtDebug.Name = "txtDebug";
            this.txtDebug.ReadOnly = true;
            this.txtDebug.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDebug.Size = new System.Drawing.Size(1505, 69);
            this.txtDebug.TabIndex = 5;
            // 
            // cmsDebug
            // 
            this.cmsDebug.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsDebug.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearToolStripMenuItem});
            this.cmsDebug.Name = "cmsDebug";
            this.cmsDebug.Size = new System.Drawing.Size(102, 26);
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.txtDebug, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1511, 700);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1511, 700);
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMain";
            this.Text = "Ladybug";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Shown += new System.EventHandler(this.frmMain_Shown);
            this.SizeChanged += new System.EventHandler(this.frmMain_SizeChanged);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbKR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGB)).EndInit();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.cmsDebug.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timerSafetyCheck;
        private System.Windows.Forms.Timer timerStatus;
        private System.Windows.Forms.Timer PreTimerStatus;
        private System.Windows.Forms.Timer timerBlinkLamp;
        private System.Windows.Forms.Timer timerLogPeriod;
        private System.Windows.Forms.Label labelLoginID;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.PictureBox pbKR;
        private System.Windows.Forms.PictureBox pbSE;
        private System.Windows.Forms.PictureBox pbGB;
        private System.Windows.Forms.Label labelEN;
        private System.Windows.Forms.Label labelKO;
        private System.Windows.Forms.Label labelSV;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label lbStatus;
        private System.Windows.Forms.Label label1;
        private BCCustomControls.BCControls.BCLabel lbMESConn;
        private BCCustomControls.BCControls.BCLabel lbFMSConn;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label lbStartDate;
        private System.Windows.Forms.Label lbVersion;
        private System.Windows.Forms.Label lbBuildDate;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Label lableSystemTime;
        private System.Windows.Forms.Label lableSystemDate;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label labelLoginIDName;
        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private BCCustomControls.BCControls.BCButton btnSystem;
        private BCCustomControls.BCControls.BCButton btnManageEquipment;
        private BCCustomControls.BCControls.BCButton btnErrorLog;
        private BCCustomControls.BCControls.BCButton btnRecipeEdit;
        private BCCustomControls.BCControls.BCButton btnStageStatus;
        private BCCustomControls.BCControls.BCButton btnSearchData;
        private System.Windows.Forms.Label lbGrade;
        private BCCustomControls.BCControls.BCButton btnLogout;
        private System.Windows.Forms.TextBox txtDebug;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.ContextMenuStrip cmsDebug;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
    }
}

