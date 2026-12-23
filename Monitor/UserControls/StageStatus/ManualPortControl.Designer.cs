
namespace Monitor.UserControls.StageStatus
{
    partial class ManualPortControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManualPortControl));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tlpControl = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.togShutter = new BCCustomControls.BCControls.BCToggleButton();
            this.togDamper = new BCCustomControls.BCControls.BCToggleButton();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.cbInterLockBypass = new System.Windows.Forms.CheckBox();
            this.togTrayUpDown = new BCCustomControls.BCControls.BCToggleButton();
            this.imgPlcControl = new System.Windows.Forms.ImageList(this.components);
            this.labelTrayControl = new System.Windows.Forms.Label();
            this.btnEmergencyStop = new BCCustomControls.BCControls.BCButton();
            this.togSideAlign = new BCCustomControls.BCControls.BCToggleButton();
            this.togFrontAlign = new BCCustomControls.BCControls.BCToggleButton();
            this.btnServoLeft = new BCCustomControls.BCControls.BCButton();
            this.togJogEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.btnServoHome = new BCCustomControls.BCControls.BCButton();
            this.btnServoRight = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.btnCylSpdMan = new BCCustomControls.BCControls.BCButton();
            this.btnCylSpdProd = new BCCustomControls.BCControls.BCButton();
            this.txtCylSpdMan = new System.Windows.Forms.TextBox();
            this.bcLabel6 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel7 = new BCCustomControls.BCControls.BCLabel();
            this.txtCylSpdProd = new System.Windows.Forms.TextBox();
            this.bcLabel11 = new BCCustomControls.BCControls.BCLabel();
            this.txtTrayUpTimeOut = new System.Windows.Forms.TextBox();
            this.btnTrayUpTimeOut = new BCCustomControls.BCControls.BCButton();
            this.bcLabel18 = new BCCustomControls.BCControls.BCLabel();
            this.txtVelocity = new System.Windows.Forms.TextBox();
            this.btnVelocity = new BCCustomControls.BCControls.BCButton();
            this.bcLabel5 = new BCCustomControls.BCControls.BCLabel();
            this.btnResetCleanCnt = new BCCustomControls.BCControls.BCButton();
            this.tlpSensorStatus = new System.Windows.Forms.TableLayoutPanel();
            this.labelSensorStatus = new System.Windows.Forms.Label();
            this.dgvIoList = new System.Windows.Forms.DataGridView();
            this.labelSelectIO = new System.Windows.Forms.Label();
            this.cbSelectIO = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.timerRenew = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewImageColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tlpControl.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel11.SuspendLayout();
            this.tlpSensorStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIoList)).BeginInit();
            this.tableLayoutPanel12.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.875F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.125F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.59375F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.5625F));
            this.tableLayoutPanel2.Controls.Add(this.panel1, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.tlpSensorStatus, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel12, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.8F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44.2F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1280, 500);
            this.tableLayoutPanel2.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.tlpControl);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(878, 3);
            this.panel1.Name = "panel1";
            this.tableLayoutPanel2.SetRowSpan(this.panel1, 2);
            this.panel1.Size = new System.Drawing.Size(399, 494);
            this.panel1.TabIndex = 0;
            // 
            // tlpControl
            // 
            this.tlpControl.AutoSize = true;
            this.tlpControl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpControl.ColumnCount = 1;
            this.tlpControl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpControl.Controls.Add(this.tableLayoutPanel9, 0, 2);
            this.tlpControl.Controls.Add(this.tableLayoutPanel5, 0, 0);
            this.tlpControl.Controls.Add(this.tableLayoutPanel11, 0, 1);
            this.tlpControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpControl.Location = new System.Drawing.Point(0, 0);
            this.tlpControl.Name = "tlpControl";
            this.tlpControl.RowCount = 3;
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tlpControl.Size = new System.Drawing.Size(399, 390);
            this.tlpControl.TabIndex = 13;
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel9.ColumnCount = 3;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.56643F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.04195F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.39161F));
            this.tableLayoutPanel9.Controls.Add(this.label9, 0, 0);
            this.tableLayoutPanel9.Controls.Add(this.togShutter, 0, 1);
            this.tableLayoutPanel9.Controls.Add(this.togDamper, 1, 1);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(0, 310);
            this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 2;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(399, 80);
            this.tableLayoutPanel9.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel9.SetColumnSpan(this.label9, 3);
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(3, 3);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(393, 24);
            this.label9.TabIndex = 18;
            this.label9.Text = "Door Control";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // togShutter
            // 
            this.togShutter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togShutter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togShutter.FbOffColor = System.Drawing.Color.Silver;
            this.togShutter.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togShutter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togShutter.ForeColor = System.Drawing.Color.Black;
            this.togShutter.Image = global::Monitor.Properties.Resources.shutter;
            this.togShutter.Location = new System.Drawing.Point(3, 33);
            this.togShutter.MinimumSize = new System.Drawing.Size(45, 22);
            this.togShutter.Name = "togShutter";
            this.togShutter.OffBackColor = System.Drawing.Color.Silver;
            this.togShutter.OffText = "Shutter Close";
            this.togShutter.OffToggleColor = System.Drawing.Color.DimGray;
            this.togShutter.OnBackColor = System.Drawing.Color.Silver;
            this.togShutter.OnText = "Shutter Open";
            this.togShutter.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togShutter.Size = new System.Drawing.Size(127, 44);
            this.togShutter.TabIndex = 0;
            this.togShutter.ThinButton = true;
            this.togShutter.UseRound = false;
            this.togShutter.UseText = true;
            this.togShutter.UseVisualStyleBackColor = true;
            this.togShutter.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togDamper
            // 
            this.togDamper.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDamper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDamper.FbOffColor = System.Drawing.Color.Silver;
            this.togDamper.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDamper.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDamper.ForeColor = System.Drawing.Color.Black;
            this.togDamper.Image = global::Monitor.Properties.Resources.damper;
            this.togDamper.Location = new System.Drawing.Point(136, 33);
            this.togDamper.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDamper.Name = "togDamper";
            this.togDamper.OffBackColor = System.Drawing.Color.Silver;
            this.togDamper.OffText = "Damper Close";
            this.togDamper.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDamper.OnBackColor = System.Drawing.Color.Silver;
            this.togDamper.OnText = "Damper Open";
            this.togDamper.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDamper.Size = new System.Drawing.Size(125, 44);
            this.togDamper.TabIndex = 0;
            this.togDamper.ThinButton = true;
            this.togDamper.UseRound = false;
            this.togDamper.UseText = true;
            this.togDamper.UseVisualStyleBackColor = true;
            this.togDamper.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33332F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tableLayoutPanel5.Controls.Add(this.cbInterLockBypass, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.togTrayUpDown, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelTrayControl, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnEmergencyStop, 2, 2);
            this.tableLayoutPanel5.Controls.Add(this.togSideAlign, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.togFrontAlign, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnServoLeft, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.togJogEnable, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.btnServoHome, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.btnServoRight, 2, 3);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 4;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.00249F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.99751F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(399, 150);
            this.tableLayoutPanel5.TabIndex = 11;
            // 
            // cbInterLockBypass
            // 
            this.cbInterLockBypass.AutoSize = true;
            this.cbInterLockBypass.Location = new System.Drawing.Point(135, 78);
            this.cbInterLockBypass.Name = "cbInterLockBypass";
            this.cbInterLockBypass.Size = new System.Drawing.Size(118, 16);
            this.cbInterLockBypass.TabIndex = 25;
            this.cbInterLockBypass.Text = "Interlock Bypass";
            this.cbInterLockBypass.UseVisualStyleBackColor = true;
            this.cbInterLockBypass.Visible = false;
            this.cbInterLockBypass.CheckedChanged += new System.EventHandler(this.cbInterLockBypass_CheckedChanged);
            // 
            // togTrayUpDown
            // 
            this.togTrayUpDown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togTrayUpDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togTrayUpDown.FbOffColor = System.Drawing.Color.Silver;
            this.togTrayUpDown.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togTrayUpDown.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togTrayUpDown.ForeColor = System.Drawing.Color.Black;
            this.togTrayUpDown.ImageIndex = 33;
            this.togTrayUpDown.ImageList = this.imgPlcControl;
            this.togTrayUpDown.Location = new System.Drawing.Point(268, 33);
            this.togTrayUpDown.MinimumSize = new System.Drawing.Size(45, 22);
            this.togTrayUpDown.Name = "togTrayUpDown";
            this.togTrayUpDown.OffBackColor = System.Drawing.Color.Silver;
            this.togTrayUpDown.OffText = "Tray DOWN";
            this.togTrayUpDown.OffToggleColor = System.Drawing.Color.DimGray;
            this.togTrayUpDown.OnBackColor = System.Drawing.Color.Silver;
            this.togTrayUpDown.OnText = "Tray UP";
            this.togTrayUpDown.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togTrayUpDown.Size = new System.Drawing.Size(128, 39);
            this.togTrayUpDown.TabIndex = 14;
            this.togTrayUpDown.ThinButton = true;
            this.togTrayUpDown.UseRound = false;
            this.togTrayUpDown.UseText = true;
            this.togTrayUpDown.UseVisualStyleBackColor = true;
            this.togTrayUpDown.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // imgPlcControl
            // 
            this.imgPlcControl.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgPlcControl.ImageStream")));
            this.imgPlcControl.TransparentColor = System.Drawing.Color.Transparent;
            this.imgPlcControl.Images.SetKeyName(0, "align14.png");
            this.imgPlcControl.Images.SetKeyName(1, "align23.png");
            this.imgPlcControl.Images.SetKeyName(2, "Ambient_Temp_Fan_FA2.png");
            this.imgPlcControl.Images.SetKeyName(3, "Ambient_Temp_Fan_FA3.png");
            this.imgPlcControl.Images.SetKeyName(4, "bettercell.png");
            this.imgPlcControl.Images.SetKeyName(5, "damper.png");
            this.imgPlcControl.Images.SetKeyName(6, "door.png");
            this.imgPlcControl.Images.SetKeyName(7, "door_center.png");
            this.imgPlcControl.Images.SetKeyName(8, "door_side.png");
            this.imgPlcControl.Images.SetKeyName(9, "down.png");
            this.imgPlcControl.Images.SetKeyName(10, "download.png");
            this.imgPlcControl.Images.SetKeyName(11, "estop_off.png");
            this.imgPlcControl.Images.SetKeyName(12, "estop_on.png");
            this.imgPlcControl.Images.SetKeyName(13, "fwdbwd.png");
            this.imgPlcControl.Images.SetKeyName(14, "home.png");
            this.imgPlcControl.Images.SetKeyName(15, "level.png");
            this.imgPlcControl.Images.SetKeyName(16, "next.png");
            this.imgPlcControl.Images.SetKeyName(17, "ng.png");
            this.imgPlcControl.Images.SetKeyName(18, "ng_red.png");
            this.imgPlcControl.Images.SetKeyName(19, "northvolt.png");
            this.imgPlcControl.Images.SetKeyName(20, "ok.png");
            this.imgPlcControl.Images.SetKeyName(21, "password.png");
            this.imgPlcControl.Images.SetKeyName(22, "pause.png");
            this.imgPlcControl.Images.SetKeyName(23, "poweron.png");
            this.imgPlcControl.Images.SetKeyName(24, "reset.png");
            this.imgPlcControl.Images.SetKeyName(25, "search.png");
            this.imgPlcControl.Images.SetKeyName(26, "shutter.png");
            this.imgPlcControl.Images.SetKeyName(27, "start.png");
            this.imgPlcControl.Images.SetKeyName(28, "stop.png");
            this.imgPlcControl.Images.SetKeyName(29, "Temp_Fan_Normal_Empty.png");
            this.imgPlcControl.Images.SetKeyName(30, "Temp_Fan_Normal_Empty_reverse.png");
            this.imgPlcControl.Images.SetKeyName(31, "tower.png");
            this.imgPlcControl.Images.SetKeyName(32, "up.png");
            this.imgPlcControl.Images.SetKeyName(33, "updown.png");
            this.imgPlcControl.Images.SetKeyName(34, "upload.png");
            this.imgPlcControl.Images.SetKeyName(35, "user.png");
            this.imgPlcControl.Images.SetKeyName(36, "vacuum.png");
            this.imgPlcControl.Images.SetKeyName(37, "vacuum_main.png");
            this.imgPlcControl.Images.SetKeyName(38, "vent.png");
            this.imgPlcControl.Images.SetKeyName(39, "left.png");
            this.imgPlcControl.Images.SetKeyName(40, "leftload.png");
            this.imgPlcControl.Images.SetKeyName(41, "right.png");
            this.imgPlcControl.Images.SetKeyName(42, "rightload.png");
            this.imgPlcControl.Images.SetKeyName(43, "leftright.png");
            // 
            // labelTrayControl
            // 
            this.labelTrayControl.AutoSize = true;
            this.labelTrayControl.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel5.SetColumnSpan(this.labelTrayControl, 3);
            this.labelTrayControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTrayControl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTrayControl.ForeColor = System.Drawing.Color.White;
            this.labelTrayControl.Location = new System.Drawing.Point(3, 3);
            this.labelTrayControl.Margin = new System.Windows.Forms.Padding(3);
            this.labelTrayControl.Name = "labelTrayControl";
            this.labelTrayControl.Size = new System.Drawing.Size(393, 24);
            this.labelTrayControl.TabIndex = 18;
            this.labelTrayControl.Text = "Tray Control";
            this.labelTrayControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEmergencyStop
            // 
            this.btnEmergencyStop.BackColor = System.Drawing.Color.Silver;
            this.btnEmergencyStop.BackgroundColor = System.Drawing.Color.Silver;
            this.btnEmergencyStop.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnEmergencyStop.BorderRadius = 10;
            this.btnEmergencyStop.BorderSize = 0;
            this.btnEmergencyStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmergencyStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEmergencyStop.FbOffColor = System.Drawing.Color.Silver;
            this.btnEmergencyStop.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnEmergencyStop.FlatAppearance.BorderSize = 0;
            this.btnEmergencyStop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnEmergencyStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmergencyStop.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmergencyStop.ForeColor = System.Drawing.Color.Black;
            this.btnEmergencyStop.Location = new System.Drawing.Point(268, 78);
            this.btnEmergencyStop.Name = "btnEmergencyStop";
            this.btnEmergencyStop.Size = new System.Drawing.Size(128, 24);
            this.btnEmergencyStop.TabIndex = 24;
            this.btnEmergencyStop.Text = "Emergency Stop";
            this.btnEmergencyStop.TextColor = System.Drawing.Color.Black;
            this.btnEmergencyStop.UseVisualStyleBackColor = false;
            this.btnEmergencyStop.Click += new System.EventHandler(this.Control_Click);
            // 
            // togSideAlign
            // 
            this.togSideAlign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togSideAlign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togSideAlign.FbOffColor = System.Drawing.Color.Silver;
            this.togSideAlign.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togSideAlign.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togSideAlign.ForeColor = System.Drawing.Color.Black;
            this.togSideAlign.Image = global::Monitor.Properties.Resources.align14;
            this.togSideAlign.Location = new System.Drawing.Point(3, 33);
            this.togSideAlign.MinimumSize = new System.Drawing.Size(45, 22);
            this.togSideAlign.Name = "togSideAlign";
            this.togSideAlign.OffBackColor = System.Drawing.Color.Silver;
            this.togSideAlign.OffText = "Side Align BWD";
            this.togSideAlign.OffToggleColor = System.Drawing.Color.DimGray;
            this.togSideAlign.OnBackColor = System.Drawing.Color.Silver;
            this.togSideAlign.OnText = "Side Align FWD";
            this.togSideAlign.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togSideAlign.Size = new System.Drawing.Size(126, 39);
            this.togSideAlign.TabIndex = 0;
            this.togSideAlign.ThinButton = true;
            this.togSideAlign.UseRound = false;
            this.togSideAlign.UseText = true;
            this.togSideAlign.UseVisualStyleBackColor = true;
            this.togSideAlign.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togFrontAlign
            // 
            this.togFrontAlign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togFrontAlign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togFrontAlign.FbOffColor = System.Drawing.Color.Silver;
            this.togFrontAlign.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togFrontAlign.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togFrontAlign.ForeColor = System.Drawing.Color.Black;
            this.togFrontAlign.Image = global::Monitor.Properties.Resources.align23;
            this.togFrontAlign.Location = new System.Drawing.Point(135, 33);
            this.togFrontAlign.MinimumSize = new System.Drawing.Size(45, 22);
            this.togFrontAlign.Name = "togFrontAlign";
            this.togFrontAlign.OffBackColor = System.Drawing.Color.Silver;
            this.togFrontAlign.OffText = "Front Align BWD";
            this.togFrontAlign.OffToggleColor = System.Drawing.Color.DimGray;
            this.togFrontAlign.OnBackColor = System.Drawing.Color.Silver;
            this.togFrontAlign.OnText = "Front Align FWD";
            this.togFrontAlign.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togFrontAlign.Size = new System.Drawing.Size(127, 39);
            this.togFrontAlign.TabIndex = 0;
            this.togFrontAlign.ThinButton = true;
            this.togFrontAlign.UseRound = false;
            this.togFrontAlign.UseText = true;
            this.togFrontAlign.UseVisualStyleBackColor = true;
            this.togFrontAlign.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // btnServoLeft
            // 
            this.btnServoLeft.BackColor = System.Drawing.Color.Silver;
            this.btnServoLeft.BackgroundColor = System.Drawing.Color.Silver;
            this.btnServoLeft.BorderColor = System.Drawing.Color.DimGray;
            this.btnServoLeft.BorderRadius = 0;
            this.btnServoLeft.BorderSize = 2;
            this.btnServoLeft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServoLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServoLeft.FbOffColor = System.Drawing.Color.Silver;
            this.btnServoLeft.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnServoLeft.FlatAppearance.BorderSize = 0;
            this.btnServoLeft.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnServoLeft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServoLeft.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoLeft.ForeColor = System.Drawing.Color.Black;
            this.btnServoLeft.ImageIndex = 40;
            this.btnServoLeft.ImageList = this.imgPlcControl;
            this.btnServoLeft.Location = new System.Drawing.Point(3, 108);
            this.btnServoLeft.Name = "btnServoLeft";
            this.btnServoLeft.Size = new System.Drawing.Size(126, 39);
            this.btnServoLeft.TabIndex = 1;
            this.btnServoLeft.TextColor = System.Drawing.Color.Black;
            this.btnServoLeft.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnServoLeft.UseVisualStyleBackColor = false;
            this.btnServoLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnServoLeft_MouseDown);
            this.btnServoLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnServoLeft_MouseUp);
            // 
            // togJogEnable
            // 
            this.togJogEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togJogEnable.FbOffColor = System.Drawing.Color.Silver;
            this.togJogEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togJogEnable.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togJogEnable.Location = new System.Drawing.Point(3, 78);
            this.togJogEnable.MinimumSize = new System.Drawing.Size(45, 22);
            this.togJogEnable.Name = "togJogEnable";
            this.togJogEnable.OffBackColor = System.Drawing.Color.Gray;
            this.togJogEnable.OffText = "JOG Disable";
            this.togJogEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togJogEnable.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togJogEnable.OnText = "JOG Enable";
            this.togJogEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togJogEnable.Size = new System.Drawing.Size(126, 24);
            this.togJogEnable.TabIndex = 0;
            this.togJogEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.togJogEnable.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.togJogEnable.ThinButton = false;
            this.togJogEnable.UseRound = true;
            this.togJogEnable.UseText = true;
            this.togJogEnable.UseVisualStyleBackColor = true;
            this.togJogEnable.CheckedChanged += new System.EventHandler(this.togJog_CheckedChanged);
            // 
            // btnServoHome
            // 
            this.btnServoHome.BackColor = System.Drawing.Color.Silver;
            this.btnServoHome.BackgroundColor = System.Drawing.Color.Silver;
            this.btnServoHome.BorderColor = System.Drawing.Color.DimGray;
            this.btnServoHome.BorderRadius = 0;
            this.btnServoHome.BorderSize = 2;
            this.btnServoHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServoHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServoHome.FbOffColor = System.Drawing.Color.Silver;
            this.btnServoHome.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnServoHome.FlatAppearance.BorderSize = 0;
            this.btnServoHome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnServoHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServoHome.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoHome.ForeColor = System.Drawing.Color.Black;
            this.btnServoHome.Image = ((System.Drawing.Image)(resources.GetObject("btnServoHome.Image")));
            this.btnServoHome.Location = new System.Drawing.Point(135, 108);
            this.btnServoHome.Name = "btnServoHome";
            this.btnServoHome.Size = new System.Drawing.Size(127, 39);
            this.btnServoHome.TabIndex = 1;
            this.btnServoHome.TextColor = System.Drawing.Color.Black;
            this.btnServoHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnServoHome.UseVisualStyleBackColor = false;
            this.btnServoHome.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnServoRight
            // 
            this.btnServoRight.BackColor = System.Drawing.Color.Silver;
            this.btnServoRight.BackgroundColor = System.Drawing.Color.Silver;
            this.btnServoRight.BorderColor = System.Drawing.Color.DimGray;
            this.btnServoRight.BorderRadius = 0;
            this.btnServoRight.BorderSize = 2;
            this.btnServoRight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServoRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServoRight.FbOffColor = System.Drawing.Color.Silver;
            this.btnServoRight.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnServoRight.FlatAppearance.BorderSize = 0;
            this.btnServoRight.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnServoRight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServoRight.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoRight.ForeColor = System.Drawing.Color.Black;
            this.btnServoRight.ImageIndex = 42;
            this.btnServoRight.ImageList = this.imgPlcControl;
            this.btnServoRight.Location = new System.Drawing.Point(268, 108);
            this.btnServoRight.Name = "btnServoRight";
            this.btnServoRight.Size = new System.Drawing.Size(128, 39);
            this.btnServoRight.TabIndex = 1;
            this.btnServoRight.TextColor = System.Drawing.Color.Black;
            this.btnServoRight.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnServoRight.UseVisualStyleBackColor = false;
            this.btnServoRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnServoRight_MouseDown);
            this.btnServoRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnServoRight_MouseUp);
            // 
            // tableLayoutPanel11
            // 
            this.tableLayoutPanel11.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel11.ColumnCount = 3;
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableLayoutPanel11.Controls.Add(this.label7, 0, 0);
            this.tableLayoutPanel11.Controls.Add(this.btnCylSpdMan, 2, 2);
            this.tableLayoutPanel11.Controls.Add(this.btnCylSpdProd, 2, 1);
            this.tableLayoutPanel11.Controls.Add(this.txtCylSpdMan, 1, 2);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel6, 0, 1);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel7, 0, 2);
            this.tableLayoutPanel11.Controls.Add(this.txtCylSpdProd, 1, 1);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel11, 0, 4);
            this.tableLayoutPanel11.Controls.Add(this.txtTrayUpTimeOut, 1, 4);
            this.tableLayoutPanel11.Controls.Add(this.btnTrayUpTimeOut, 2, 4);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel18, 0, 3);
            this.tableLayoutPanel11.Controls.Add(this.txtVelocity, 1, 3);
            this.tableLayoutPanel11.Controls.Add(this.btnVelocity, 2, 3);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel5, 0, 5);
            this.tableLayoutPanel11.Controls.Add(this.btnResetCleanCnt, 2, 5);
            this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel11.Location = new System.Drawing.Point(0, 150);
            this.tableLayoutPanel11.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel11.Name = "tableLayoutPanel11";
            this.tableLayoutPanel11.RowCount = 6;
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel11.Size = new System.Drawing.Size(399, 160);
            this.tableLayoutPanel11.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel11.SetColumnSpan(this.label7, 3);
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(3, 3);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(393, 24);
            this.label7.TabIndex = 18;
            this.label7.Text = "Tray Setting";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCylSpdMan
            // 
            this.btnCylSpdMan.BackColor = System.Drawing.Color.Silver;
            this.btnCylSpdMan.BackgroundColor = System.Drawing.Color.Silver;
            this.btnCylSpdMan.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCylSpdMan.BorderRadius = 10;
            this.btnCylSpdMan.BorderSize = 0;
            this.btnCylSpdMan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCylSpdMan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCylSpdMan.FbOffColor = System.Drawing.Color.Silver;
            this.btnCylSpdMan.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnCylSpdMan.FlatAppearance.BorderSize = 0;
            this.btnCylSpdMan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnCylSpdMan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCylSpdMan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCylSpdMan.ForeColor = System.Drawing.Color.Black;
            this.btnCylSpdMan.Location = new System.Drawing.Point(313, 59);
            this.btnCylSpdMan.Name = "btnCylSpdMan";
            this.btnCylSpdMan.Size = new System.Drawing.Size(83, 20);
            this.btnCylSpdMan.TabIndex = 6;
            this.btnCylSpdMan.Text = "Set";
            this.btnCylSpdMan.TextColor = System.Drawing.Color.Black;
            this.btnCylSpdMan.UseVisualStyleBackColor = false;
            this.btnCylSpdMan.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnCylSpdProd
            // 
            this.btnCylSpdProd.BackColor = System.Drawing.Color.Silver;
            this.btnCylSpdProd.BackgroundColor = System.Drawing.Color.Silver;
            this.btnCylSpdProd.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCylSpdProd.BorderRadius = 10;
            this.btnCylSpdProd.BorderSize = 0;
            this.btnCylSpdProd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCylSpdProd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCylSpdProd.FbOffColor = System.Drawing.Color.Silver;
            this.btnCylSpdProd.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnCylSpdProd.FlatAppearance.BorderSize = 0;
            this.btnCylSpdProd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnCylSpdProd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCylSpdProd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCylSpdProd.ForeColor = System.Drawing.Color.Black;
            this.btnCylSpdProd.Location = new System.Drawing.Point(313, 33);
            this.btnCylSpdProd.Name = "btnCylSpdProd";
            this.btnCylSpdProd.Size = new System.Drawing.Size(83, 20);
            this.btnCylSpdProd.TabIndex = 6;
            this.btnCylSpdProd.Text = "Set";
            this.btnCylSpdProd.TextColor = System.Drawing.Color.Black;
            this.btnCylSpdProd.UseVisualStyleBackColor = false;
            this.btnCylSpdProd.Click += new System.EventHandler(this.Control_Click);
            // 
            // txtCylSpdMan
            // 
            this.txtCylSpdMan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCylSpdMan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCylSpdMan.ForeColor = System.Drawing.Color.DimGray;
            this.txtCylSpdMan.Location = new System.Drawing.Point(246, 59);
            this.txtCylSpdMan.Name = "txtCylSpdMan";
            this.txtCylSpdMan.Size = new System.Drawing.Size(61, 23);
            this.txtCylSpdMan.TabIndex = 5;
            // 
            // bcLabel6
            // 
            this.bcLabel6.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel6.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel6.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel6.BorderRadius = 5;
            this.bcLabel6.BorderSize = 0;
            this.bcLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel6.ForeColor = System.Drawing.Color.Black;
            this.bcLabel6.Location = new System.Drawing.Point(3, 33);
            this.bcLabel6.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel6.Name = "bcLabel6";
            this.bcLabel6.Size = new System.Drawing.Size(237, 20);
            this.bcLabel6.TabIndex = 3;
            this.bcLabel6.Text = "Jog Speed(0~10mm/sec)";
            this.bcLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel6.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel7
            // 
            this.bcLabel7.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel7.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel7.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel7.BorderRadius = 5;
            this.bcLabel7.BorderSize = 0;
            this.bcLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel7.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel7.ForeColor = System.Drawing.Color.Black;
            this.bcLabel7.Location = new System.Drawing.Point(3, 59);
            this.bcLabel7.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel7.Name = "bcLabel7";
            this.bcLabel7.Size = new System.Drawing.Size(237, 20);
            this.bcLabel7.TabIndex = 3;
            this.bcLabel7.Text = "Move Speed(0~43mm/sec)";
            this.bcLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel7.TextColor = System.Drawing.Color.Black;
            // 
            // txtCylSpdProd
            // 
            this.txtCylSpdProd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCylSpdProd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCylSpdProd.ForeColor = System.Drawing.Color.DimGray;
            this.txtCylSpdProd.Location = new System.Drawing.Point(246, 33);
            this.txtCylSpdProd.Name = "txtCylSpdProd";
            this.txtCylSpdProd.Size = new System.Drawing.Size(61, 23);
            this.txtCylSpdProd.TabIndex = 5;
            // 
            // bcLabel11
            // 
            this.bcLabel11.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel11.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel11.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel11.BorderRadius = 1;
            this.bcLabel11.BorderSize = 0;
            this.bcLabel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel11.ForeColor = System.Drawing.Color.Black;
            this.bcLabel11.Location = new System.Drawing.Point(3, 111);
            this.bcLabel11.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel11.Name = "bcLabel11";
            this.bcLabel11.Size = new System.Drawing.Size(237, 20);
            this.bcLabel11.TabIndex = 3;
            this.bcLabel11.Text = "Move Timeout(sec)";
            this.bcLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel11.TextColor = System.Drawing.Color.Black;
            // 
            // txtTrayUpTimeOut
            // 
            this.txtTrayUpTimeOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpTimeOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpTimeOut.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpTimeOut.Location = new System.Drawing.Point(246, 111);
            this.txtTrayUpTimeOut.Name = "txtTrayUpTimeOut";
            this.txtTrayUpTimeOut.Size = new System.Drawing.Size(61, 23);
            this.txtTrayUpTimeOut.TabIndex = 5;
            // 
            // btnTrayUpTimeOut
            // 
            this.btnTrayUpTimeOut.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUpTimeOut.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUpTimeOut.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayUpTimeOut.BorderRadius = 10;
            this.btnTrayUpTimeOut.BorderSize = 0;
            this.btnTrayUpTimeOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUpTimeOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUpTimeOut.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUpTimeOut.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUpTimeOut.FlatAppearance.BorderSize = 0;
            this.btnTrayUpTimeOut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUpTimeOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUpTimeOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUpTimeOut.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUpTimeOut.Location = new System.Drawing.Point(313, 111);
            this.btnTrayUpTimeOut.Name = "btnTrayUpTimeOut";
            this.btnTrayUpTimeOut.Size = new System.Drawing.Size(83, 20);
            this.btnTrayUpTimeOut.TabIndex = 6;
            this.btnTrayUpTimeOut.Text = "Set";
            this.btnTrayUpTimeOut.TextColor = System.Drawing.Color.Black;
            this.btnTrayUpTimeOut.UseVisualStyleBackColor = false;
            this.btnTrayUpTimeOut.Click += new System.EventHandler(this.Control_Click);
            // 
            // bcLabel18
            // 
            this.bcLabel18.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel18.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel18.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel18.BorderRadius = 5;
            this.bcLabel18.BorderSize = 0;
            this.bcLabel18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel18.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel18.ForeColor = System.Drawing.Color.Black;
            this.bcLabel18.Location = new System.Drawing.Point(3, 85);
            this.bcLabel18.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel18.Name = "bcLabel18";
            this.bcLabel18.Size = new System.Drawing.Size(237, 20);
            this.bcLabel18.TabIndex = 3;
            this.bcLabel18.Text = "Velocity(0~86mm/s2)";
            this.bcLabel18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel18.TextColor = System.Drawing.Color.Black;
            // 
            // txtVelocity
            // 
            this.txtVelocity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVelocity.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVelocity.ForeColor = System.Drawing.Color.DimGray;
            this.txtVelocity.Location = new System.Drawing.Point(246, 85);
            this.txtVelocity.Name = "txtVelocity";
            this.txtVelocity.Size = new System.Drawing.Size(61, 23);
            this.txtVelocity.TabIndex = 5;
            // 
            // btnVelocity
            // 
            this.btnVelocity.BackColor = System.Drawing.Color.Silver;
            this.btnVelocity.BackgroundColor = System.Drawing.Color.Silver;
            this.btnVelocity.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnVelocity.BorderRadius = 10;
            this.btnVelocity.BorderSize = 0;
            this.btnVelocity.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVelocity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVelocity.FbOffColor = System.Drawing.Color.Silver;
            this.btnVelocity.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnVelocity.FlatAppearance.BorderSize = 0;
            this.btnVelocity.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnVelocity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVelocity.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVelocity.ForeColor = System.Drawing.Color.Black;
            this.btnVelocity.Location = new System.Drawing.Point(313, 85);
            this.btnVelocity.Name = "btnVelocity";
            this.btnVelocity.Size = new System.Drawing.Size(83, 20);
            this.btnVelocity.TabIndex = 6;
            this.btnVelocity.Text = "Set";
            this.btnVelocity.TextColor = System.Drawing.Color.Black;
            this.btnVelocity.UseVisualStyleBackColor = false;
            this.btnVelocity.Click += new System.EventHandler(this.Control_Click);
            // 
            // bcLabel5
            // 
            this.bcLabel5.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel5.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel5.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel5.BorderRadius = 2;
            this.bcLabel5.BorderSize = 0;
            this.bcLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel5.ForeColor = System.Drawing.Color.Black;
            this.bcLabel5.Location = new System.Drawing.Point(3, 137);
            this.bcLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel5.Name = "bcLabel5";
            this.bcLabel5.Size = new System.Drawing.Size(237, 20);
            this.bcLabel5.TabIndex = 3;
            this.bcLabel5.Text = "Nozzle Count Reset";
            this.bcLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel5.TextColor = System.Drawing.Color.Black;
            // 
            // btnResetCleanCnt
            // 
            this.btnResetCleanCnt.BackColor = System.Drawing.Color.Silver;
            this.btnResetCleanCnt.BackgroundColor = System.Drawing.Color.Silver;
            this.btnResetCleanCnt.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnResetCleanCnt.BorderRadius = 10;
            this.btnResetCleanCnt.BorderSize = 0;
            this.btnResetCleanCnt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetCleanCnt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetCleanCnt.FbOffColor = System.Drawing.Color.Silver;
            this.btnResetCleanCnt.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnResetCleanCnt.FlatAppearance.BorderSize = 0;
            this.btnResetCleanCnt.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnResetCleanCnt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetCleanCnt.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetCleanCnt.ForeColor = System.Drawing.Color.Black;
            this.btnResetCleanCnt.Location = new System.Drawing.Point(313, 137);
            this.btnResetCleanCnt.Name = "btnResetCleanCnt";
            this.btnResetCleanCnt.Size = new System.Drawing.Size(83, 20);
            this.btnResetCleanCnt.TabIndex = 6;
            this.btnResetCleanCnt.Text = "Reset";
            this.btnResetCleanCnt.TextColor = System.Drawing.Color.Black;
            this.btnResetCleanCnt.UseVisualStyleBackColor = false;
            this.btnResetCleanCnt.Click += new System.EventHandler(this.Control_Click);
            // 
            // tlpSensorStatus
            // 
            this.tlpSensorStatus.ColumnCount = 2;
            this.tlpSensorStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSensorStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 215F));
            this.tlpSensorStatus.Controls.Add(this.labelSensorStatus, 0, 0);
            this.tlpSensorStatus.Controls.Add(this.dgvIoList, 0, 2);
            this.tlpSensorStatus.Controls.Add(this.labelSelectIO, 0, 1);
            this.tlpSensorStatus.Controls.Add(this.cbSelectIO, 1, 1);
            this.tlpSensorStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSensorStatus.Location = new System.Drawing.Point(3, 3);
            this.tlpSensorStatus.Name = "tlpSensorStatus";
            this.tlpSensorStatus.RowCount = 3;
            this.tableLayoutPanel2.SetRowSpan(this.tlpSensorStatus, 2);
            this.tlpSensorStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpSensorStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpSensorStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSensorStatus.Size = new System.Drawing.Size(337, 494);
            this.tlpSensorStatus.TabIndex = 1;
            // 
            // labelSensorStatus
            // 
            this.labelSensorStatus.AutoSize = true;
            this.labelSensorStatus.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tlpSensorStatus.SetColumnSpan(this.labelSensorStatus, 2);
            this.labelSensorStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSensorStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSensorStatus.ForeColor = System.Drawing.Color.White;
            this.labelSensorStatus.Location = new System.Drawing.Point(3, 3);
            this.labelSensorStatus.Margin = new System.Windows.Forms.Padding(3);
            this.labelSensorStatus.Name = "labelSensorStatus";
            this.labelSensorStatus.Size = new System.Drawing.Size(331, 24);
            this.labelSensorStatus.TabIndex = 19;
            this.labelSensorStatus.Text = "SensorStatus";
            this.labelSensorStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvIoList
            // 
            this.dgvIoList.AllowUserToAddRows = false;
            this.dgvIoList.AllowUserToDeleteRows = false;
            this.dgvIoList.AllowUserToResizeColumns = false;
            this.dgvIoList.AllowUserToResizeRows = false;
            this.dgvIoList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvIoList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvIoList.ColumnHeadersHeight = 30;
            this.dgvIoList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIoList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.tlpSensorStatus.SetColumnSpan(this.dgvIoList, 2);
            this.dgvIoList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIoList.Location = new System.Drawing.Point(3, 68);
            this.dgvIoList.MultiSelect = false;
            this.dgvIoList.Name = "dgvIoList";
            this.dgvIoList.ReadOnly = true;
            this.dgvIoList.RowHeadersVisible = false;
            this.dgvIoList.RowHeadersWidth = 62;
            this.dgvIoList.RowTemplate.Height = 23;
            this.dgvIoList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIoList.Size = new System.Drawing.Size(331, 423);
            this.dgvIoList.TabIndex = 7;
            // 
            // labelSelectIO
            // 
            this.labelSelectIO.AutoSize = true;
            this.labelSelectIO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSelectIO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSelectIO.Location = new System.Drawing.Point(3, 33);
            this.labelSelectIO.Margin = new System.Windows.Forms.Padding(3);
            this.labelSelectIO.Name = "labelSelectIO";
            this.labelSelectIO.Size = new System.Drawing.Size(116, 29);
            this.labelSelectIO.TabIndex = 20;
            this.labelSelectIO.Text = "Interface";
            this.labelSelectIO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbSelectIO
            // 
            this.cbSelectIO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSelectIO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSelectIO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSelectIO.FormattingEnabled = true;
            this.cbSelectIO.Items.AddRange(new object[] {
            "Control",
            "Vacuum",
            "Solenoid",
            "IO1",
            "IO2",
            "IO3",
            "IO4",
            "IO5",
            "IO6",
            "IO7",
            "IO8",
            "IO9",
            "IO10",
            "IO11",
            "IO12",
            "IO13",
            "IO14",
            "IO15",
            "IO16"});
            this.cbSelectIO.Location = new System.Drawing.Point(125, 33);
            this.cbSelectIO.Name = "cbSelectIO";
            this.cbSelectIO.Size = new System.Drawing.Size(209, 23);
            this.cbSelectIO.TabIndex = 21;
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 1;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel12, 2);
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Location = new System.Drawing.Point(346, 3);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 2;
            this.tableLayoutPanel2.SetRowSpan(this.tableLayoutPanel12, 2);
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34.55497F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel12.Size = new System.Drawing.Size(526, 494);
            this.tableLayoutPanel12.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.LightSeaGreen;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(3, 3);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(520, 24);
            this.label8.TabIndex = 19;
            this.label8.Text = "Layout";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerRenew
            // 
            this.timerRenew.Interval = 500;
            this.timerRenew.Tick += new System.EventHandler(this.timerRenew_Tick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridViewTextBoxColumn1.HeaderText = "No.";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 32;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "Descriptioin";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewImageColumn1
            // 
            this.dataGridViewImageColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewImageColumn1.HeaderText = "Status";
            this.dataGridViewImageColumn1.Image = ((System.Drawing.Image)(resources.GetObject("dataGridViewImageColumn1.Image")));
            this.dataGridViewImageColumn1.MinimumWidth = 8;
            this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
            this.dataGridViewImageColumn1.ReadOnly = true;
            this.dataGridViewImageColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewImageColumn1.Width = 46;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridViewTextBoxColumn3.HeaderText = "Status";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Width = 46;
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Column1.HeaderText = "No.";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 32;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "Descriptioin";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.Column3.HeaderText = "Status";
            this.Column3.Image = ((System.Drawing.Image)(resources.GetObject("Column3.Image")));
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column3.Width = 46;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Column4.HeaderText = "Status";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column4.Width = 46;
            // 
            // ManualPortControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "ManualPortControl";
            this.Size = new System.Drawing.Size(1280, 500);
            this.Load += new System.EventHandler(this.ManualMaintenanceControl_Load);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tlpControl.ResumeLayout(false);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel11.ResumeLayout(false);
            this.tableLayoutPanel11.PerformLayout();
            this.tlpSensorStatus.ResumeLayout(false);
            this.tlpSensorStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIoList)).EndInit();
            this.tableLayoutPanel12.ResumeLayout(false);
            this.tableLayoutPanel12.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tlpSensorStatus;
        private System.Windows.Forms.Label labelSensorStatus;
        private System.Windows.Forms.DataGridView dgvIoList;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewImageColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Label labelSelectIO;
        private System.Windows.Forms.ComboBox cbSelectIO;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tlpControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.CheckBox cbInterLockBypass;
        private System.Windows.Forms.Label labelTrayControl;
        public BCCustomControls.BCControls.BCButton btnEmergencyStop;
        public BCCustomControls.BCControls.BCToggleButton togSideAlign;
        public BCCustomControls.BCControls.BCToggleButton togFrontAlign;
        public BCCustomControls.BCControls.BCButton btnServoLeft;
        private BCCustomControls.BCControls.BCToggleButton togJogEnable;
        public BCCustomControls.BCControls.BCButton btnServoHome;
        public BCCustomControls.BCControls.BCButton btnServoRight;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel11;
        private System.Windows.Forms.Label label7;
        public BCCustomControls.BCControls.BCButton btnCylSpdMan;
        public BCCustomControls.BCControls.BCButton btnCylSpdProd;
        private System.Windows.Forms.TextBox txtCylSpdMan;
        private BCCustomControls.BCControls.BCLabel bcLabel6;
        private BCCustomControls.BCControls.BCLabel bcLabel7;
        private System.Windows.Forms.TextBox txtCylSpdProd;
        private BCCustomControls.BCControls.BCLabel bcLabel11;
        private System.Windows.Forms.TextBox txtTrayUpTimeOut;
        public BCCustomControls.BCControls.BCButton btnTrayUpTimeOut;
        private BCCustomControls.BCControls.BCLabel bcLabel18;
        private System.Windows.Forms.TextBox txtVelocity;
        public BCCustomControls.BCControls.BCButton btnVelocity;
        private BCCustomControls.BCControls.BCLabel bcLabel5;
        public BCCustomControls.BCControls.BCButton btnResetCleanCnt;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.Label label9;
        public BCCustomControls.BCControls.BCToggleButton togShutter;
        public BCCustomControls.BCControls.BCToggleButton togDamper;
        private System.Windows.Forms.ImageList imgPlcControl;
        private System.Windows.Forms.Timer timerRenew;
        public BCCustomControls.BCControls.BCToggleButton togTrayUpDown;
    }
}
