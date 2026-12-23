
namespace Monitor.UserControls
{
    partial class MaintenanceControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaintenanceControl));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvIoList = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewImageColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tlpControl = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.labelMainControl = new System.Windows.Forms.Label();
            this.togDriveEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.btnAlarmReset = new BCCustomControls.BCControls.BCButton();
            this.imgPlcControl = new System.Windows.Forms.ImageList(this.components);
            this.btnRepeatIO = new BCCustomControls.BCControls.BCButton();
            this.cbInterlockBypass = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btnModeSet = new BCCustomControls.BCControls.BCButton();
            this.labelProductionMode = new System.Windows.Forms.Label();
            this.radProduct = new BCCustomControls.BCControls.BCRadioButton();
            this.radManual = new BCCustomControls.BCControls.BCRadioButton();
            this.radMaint = new BCCustomControls.BCControls.BCRadioButton();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.btnForceStop = new BCCustomControls.BCControls.BCButton();
            this.btnEquipmentInit = new BCCustomControls.BCControls.BCButton();
            this.labelTrayControl = new System.Windows.Forms.Label();
            this.btnTrayDown = new BCCustomControls.BCControls.BCButton();
            this.togSideAlign = new BCCustomControls.BCControls.BCToggleButton();
            this.btnJogHome = new BCCustomControls.BCControls.BCButton();
            this.togFrontAlign = new BCCustomControls.BCControls.BCToggleButton();
            this.togJogEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.btnTrayUp = new BCCustomControls.BCControls.BCButton();
            this.togCalCylinder = new BCCustomControls.BCControls.BCToggleButton();
            this.togHvPower = new BCCustomControls.BCControls.BCToggleButton();
            this.togCalPower = new BCCustomControls.BCControls.BCToggleButton();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.dgvVacOffset = new System.Windows.Forms.DataGridView();
            this.colVacuumRange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVacSvr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVacSmc1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVacSmc2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVacSmc3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.btnVacOffsetWrite = new BCCustomControls.BCControls.BCButton();
            this.btnVacOffsetRead = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.togVacuumLane1 = new BCCustomControls.BCControls.BCToggleButton();
            this.btnServoValueV = new BCCustomControls.BCControls.BCButton();
            this.togVacuumLane2 = new BCCustomControls.BCControls.BCToggleButton();
            this.btnServoValueP = new BCCustomControls.BCControls.BCButton();
            this.togVacuumLane3 = new BCCustomControls.BCControls.BCToggleButton();
            this.bcLabel13 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel14 = new BCCustomControls.BCControls.BCLabel();
            this.txtServoValueP = new System.Windows.Forms.TextBox();
            this.txtServoValueV = new System.Windows.Forms.TextBox();
            this.togMainVacuum = new BCCustomControls.BCControls.BCToggleButton();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.togShutter = new BCCustomControls.BCControls.BCToggleButton();
            this.label6 = new System.Windows.Forms.Label();
            this.togDamper = new BCCustomControls.BCControls.BCToggleButton();
            this.togDoorCenter2 = new BCCustomControls.BCControls.BCToggleButton();
            this.togDoorCenter1 = new BCCustomControls.BCControls.BCToggleButton();
            this.togDoorOutlet = new BCCustomControls.BCControls.BCToggleButton();
            this.togDoorInlet = new BCCustomControls.BCControls.BCToggleButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.togVentLane1 = new BCCustomControls.BCControls.BCToggleButton();
            this.togVentLane2 = new BCCustomControls.BCControls.BCToggleButton();
            this.togVentLane3 = new BCCustomControls.BCControls.BCToggleButton();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCylSpdMan = new BCCustomControls.BCControls.BCButton();
            this.bcLabel3 = new BCCustomControls.BCControls.BCLabel();
            this.btnCylSpdProd = new BCCustomControls.BCControls.BCButton();
            this.bcLabel4 = new BCCustomControls.BCControls.BCLabel();
            this.txtCylSpdMan = new System.Windows.Forms.TextBox();
            this.bcLabel6 = new BCCustomControls.BCControls.BCLabel();
            this.btnTrayUpPos1 = new BCCustomControls.BCControls.BCButton();
            this.txtCylSpdProd = new System.Windows.Forms.TextBox();
            this.bcLabel7 = new BCCustomControls.BCControls.BCLabel();
            this.txtTrayDownPos = new System.Windows.Forms.TextBox();
            this.btnTrayDownPos = new BCCustomControls.BCControls.BCButton();
            this.txtTrayUpPos1 = new System.Windows.Forms.TextBox();
            this.bcLabel1 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel2 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel16 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel17 = new BCCustomControls.BCControls.BCLabel();
            this.txtTrayUpPos2 = new System.Windows.Forms.TextBox();
            this.txtTrayUpPos3 = new System.Windows.Forms.TextBox();
            this.txtTrayUpPos4 = new System.Windows.Forms.TextBox();
            this.txtTrayUpPos5 = new System.Windows.Forms.TextBox();
            this.btnTrayUpPos2 = new BCCustomControls.BCControls.BCButton();
            this.btnTrayUpPos3 = new BCCustomControls.BCControls.BCButton();
            this.btnTrayUpPos4 = new BCCustomControls.BCControls.BCButton();
            this.btnTrayUpPos5 = new BCCustomControls.BCControls.BCButton();
            this.bcLabel18 = new BCCustomControls.BCControls.BCLabel();
            this.txtVelocity = new System.Windows.Forms.TextBox();
            this.btnVelocity = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.bcLabel12 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel11 = new BCCustomControls.BCControls.BCLabel();
            this.bcLabel10 = new BCCustomControls.BCControls.BCLabel();
            this.btnDownHoldTime = new BCCustomControls.BCControls.BCButton();
            this.btnUpHoldTime = new BCCustomControls.BCControls.BCButton();
            this.txtSeqDelay = new System.Windows.Forms.TextBox();
            this.txtTrayUpTimeOut = new System.Windows.Forms.TextBox();
            this.txtTrayDownTimeOut = new System.Windows.Forms.TextBox();
            this.btnSeqDelay = new BCCustomControls.BCControls.BCButton();
            this.bcLabel5 = new BCCustomControls.BCControls.BCLabel();
            this.btnResetCleanCnt = new BCCustomControls.BCControls.BCButton();
            this.tlpSensorStatus = new System.Windows.Forms.TableLayoutPanel();
            this.labelSensorStatus = new System.Windows.Forms.Label();
            this.labelSelectIO = new System.Windows.Forms.Label();
            this.cbSelectIO = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
            this.timerRenew = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewImageColumn2 = new System.Windows.Forms.DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIoList)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tlpControl.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacOffset)).BeginInit();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel11.SuspendLayout();
            this.tlpSensorStatus.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            this.SuspendLayout();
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
            this.tableLayoutPanel2.TabIndex = 9;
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
            this.tlpControl.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tlpControl.Controls.Add(this.tableLayoutPanel4, 0, 1);
            this.tlpControl.Controls.Add(this.tableLayoutPanel5, 0, 2);
            this.tlpControl.Controls.Add(this.tableLayoutPanel8, 0, 6);
            this.tlpControl.Controls.Add(this.tableLayoutPanel6, 0, 3);
            this.tlpControl.Controls.Add(this.tableLayoutPanel10, 0, 5);
            this.tlpControl.Controls.Add(this.tableLayoutPanel1, 0, 4);
            this.tlpControl.Controls.Add(this.tableLayoutPanel9, 0, 7);
            this.tlpControl.Controls.Add(this.tableLayoutPanel11, 0, 8);
            this.tlpControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpControl.Location = new System.Drawing.Point(0, 0);
            this.tlpControl.Name = "tlpControl";
            this.tlpControl.RowCount = 9;
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.tlpControl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpControl.Size = new System.Drawing.Size(382, 1690);
            this.tlpControl.TabIndex = 11;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.labelMainControl, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.togDriveEnable, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.btnAlarmReset, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.btnRepeatIO, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.cbInterlockBypass, 1, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(382, 105);
            this.tableLayoutPanel3.TabIndex = 11;
            // 
            // labelMainControl
            // 
            this.labelMainControl.AutoSize = true;
            this.labelMainControl.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel3.SetColumnSpan(this.labelMainControl, 2);
            this.labelMainControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelMainControl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMainControl.ForeColor = System.Drawing.Color.White;
            this.labelMainControl.Location = new System.Drawing.Point(3, 3);
            this.labelMainControl.Margin = new System.Windows.Forms.Padding(3);
            this.labelMainControl.Name = "labelMainControl";
            this.labelMainControl.Size = new System.Drawing.Size(376, 24);
            this.labelMainControl.TabIndex = 18;
            this.labelMainControl.Text = "Main Control";
            this.labelMainControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelMainControl.DoubleClick += new System.EventHandler(this.labelMainControl_DoubleClick);
            // 
            // togDriveEnable
            // 
            this.togDriveEnable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.togDriveEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDriveEnable.FbOffColor = System.Drawing.Color.Silver;
            this.togDriveEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDriveEnable.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDriveEnable.ForeColor = System.Drawing.Color.White;
            this.togDriveEnable.Location = new System.Drawing.Point(3, 33);
            this.togDriveEnable.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDriveEnable.Name = "togDriveEnable";
            this.togDriveEnable.OffBackColor = System.Drawing.Color.Maroon;
            this.togDriveEnable.OffText = "  Drive Disable";
            this.togDriveEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togDriveEnable.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togDriveEnable.OnText = "  Drive Enable";
            this.togDriveEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togDriveEnable.Size = new System.Drawing.Size(132, 29);
            this.togDriveEnable.TabIndex = 0;
            this.togDriveEnable.ThinButton = false;
            this.togDriveEnable.UseRound = true;
            this.togDriveEnable.UseText = true;
            this.togDriveEnable.UseVisualStyleBackColor = true;
            this.togDriveEnable.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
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
            this.btnAlarmReset.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlarmReset.ForeColor = System.Drawing.Color.Black;
            this.btnAlarmReset.ImageIndex = 7;
            this.btnAlarmReset.ImageList = this.imgPlcControl;
            this.btnAlarmReset.Location = new System.Drawing.Point(3, 68);
            this.btnAlarmReset.Name = "btnAlarmReset";
            this.btnAlarmReset.Size = new System.Drawing.Size(185, 34);
            this.btnAlarmReset.TabIndex = 1;
            this.btnAlarmReset.Text = "Alarm Reset";
            this.btnAlarmReset.TextColor = System.Drawing.Color.Black;
            this.btnAlarmReset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAlarmReset.UseVisualStyleBackColor = false;
            this.btnAlarmReset.Click += new System.EventHandler(this.Control_Click);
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
            // btnRepeatIO
            // 
            this.btnRepeatIO.BackColor = System.Drawing.Color.Silver;
            this.btnRepeatIO.BackgroundColor = System.Drawing.Color.Silver;
            this.btnRepeatIO.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnRepeatIO.BorderRadius = 10;
            this.btnRepeatIO.BorderSize = 0;
            this.btnRepeatIO.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepeatIO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRepeatIO.FbOffColor = System.Drawing.Color.Silver;
            this.btnRepeatIO.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnRepeatIO.FlatAppearance.BorderSize = 0;
            this.btnRepeatIO.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnRepeatIO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepeatIO.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRepeatIO.ForeColor = System.Drawing.Color.Black;
            this.btnRepeatIO.Location = new System.Drawing.Point(194, 68);
            this.btnRepeatIO.Name = "btnRepeatIO";
            this.btnRepeatIO.Size = new System.Drawing.Size(185, 34);
            this.btnRepeatIO.TabIndex = 19;
            this.btnRepeatIO.Text = "RepeatIO";
            this.btnRepeatIO.TextColor = System.Drawing.Color.Black;
            this.btnRepeatIO.UseVisualStyleBackColor = false;
            this.btnRepeatIO.Click += new System.EventHandler(this.btnRepeatIO_Click);
            // 
            // cbInterlockBypass
            // 
            this.cbInterlockBypass.AutoSize = true;
            this.cbInterlockBypass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbInterlockBypass.Location = new System.Drawing.Point(194, 33);
            this.cbInterlockBypass.Name = "cbInterlockBypass";
            this.cbInterlockBypass.Size = new System.Drawing.Size(185, 29);
            this.cbInterlockBypass.TabIndex = 20;
            this.cbInterlockBypass.Text = "Interlock Bypass";
            this.cbInterlockBypass.UseVisualStyleBackColor = true;
            this.cbInterlockBypass.Visible = false;
            this.cbInterlockBypass.CheckedChanged += new System.EventHandler(this.cbInterlockBypass_CheckedChanged);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.Controls.Add(this.btnModeSet, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.labelProductionMode, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.radProduct, 2, 1);
            this.tableLayoutPanel4.Controls.Add(this.radManual, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.radMaint, 1, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 105);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(382, 105);
            this.tableLayoutPanel4.TabIndex = 11;
            // 
            // btnModeSet
            // 
            this.btnModeSet.BackColor = System.Drawing.Color.Silver;
            this.btnModeSet.BackgroundColor = System.Drawing.Color.Silver;
            this.btnModeSet.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnModeSet.BorderRadius = 10;
            this.btnModeSet.BorderSize = 0;
            this.tableLayoutPanel4.SetColumnSpan(this.btnModeSet, 3);
            this.btnModeSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModeSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnModeSet.FbOffColor = System.Drawing.Color.Silver;
            this.btnModeSet.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnModeSet.FlatAppearance.BorderSize = 0;
            this.btnModeSet.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnModeSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModeSet.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModeSet.ForeColor = System.Drawing.Color.Black;
            this.btnModeSet.Location = new System.Drawing.Point(3, 68);
            this.btnModeSet.Name = "btnModeSet";
            this.btnModeSet.Size = new System.Drawing.Size(376, 34);
            this.btnModeSet.TabIndex = 7;
            this.btnModeSet.Text = "Set";
            this.btnModeSet.TextColor = System.Drawing.Color.Black;
            this.btnModeSet.UseVisualStyleBackColor = false;
            this.btnModeSet.Click += new System.EventHandler(this.Control_Click);
            // 
            // labelProductionMode
            // 
            this.labelProductionMode.AutoSize = true;
            this.labelProductionMode.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel4.SetColumnSpan(this.labelProductionMode, 3);
            this.labelProductionMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelProductionMode.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProductionMode.ForeColor = System.Drawing.Color.White;
            this.labelProductionMode.Location = new System.Drawing.Point(3, 3);
            this.labelProductionMode.Margin = new System.Windows.Forms.Padding(3);
            this.labelProductionMode.Name = "labelProductionMode";
            this.labelProductionMode.Size = new System.Drawing.Size(376, 24);
            this.labelProductionMode.TabIndex = 18;
            this.labelProductionMode.Text = "Production Mode";
            this.labelProductionMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // radProduct
            // 
            this.radProduct.CheckedColor = System.Drawing.Color.MediumTurquoise;
            this.radProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radProduct.Location = new System.Drawing.Point(257, 33);
            this.radProduct.MinimumSize = new System.Drawing.Size(0, 21);
            this.radProduct.Name = "radProduct";
            this.radProduct.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.radProduct.Size = new System.Drawing.Size(122, 29);
            this.radProduct.TabIndex = 3;
            this.radProduct.Text = "Production";
            this.radProduct.UnCheckedColor = System.Drawing.Color.Gray;
            this.radProduct.UseVisualStyleBackColor = true;
            // 
            // radManual
            // 
            this.radManual.Checked = true;
            this.radManual.CheckedColor = System.Drawing.Color.MediumTurquoise;
            this.radManual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radManual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radManual.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radManual.Location = new System.Drawing.Point(3, 33);
            this.radManual.MinimumSize = new System.Drawing.Size(0, 21);
            this.radManual.Name = "radManual";
            this.radManual.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.radManual.Size = new System.Drawing.Size(121, 29);
            this.radManual.TabIndex = 3;
            this.radManual.TabStop = true;
            this.radManual.Text = "Manual";
            this.radManual.UnCheckedColor = System.Drawing.Color.Gray;
            this.radManual.UseVisualStyleBackColor = true;
            // 
            // radMaint
            // 
            this.radMaint.CheckedColor = System.Drawing.Color.MediumTurquoise;
            this.radMaint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radMaint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radMaint.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radMaint.Location = new System.Drawing.Point(130, 33);
            this.radMaint.MinimumSize = new System.Drawing.Size(0, 21);
            this.radMaint.Name = "radMaint";
            this.radMaint.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.radMaint.Size = new System.Drawing.Size(121, 29);
            this.radMaint.TabIndex = 3;
            this.radMaint.Text = "Maintenance";
            this.radMaint.UnCheckedColor = System.Drawing.Color.Gray;
            this.radMaint.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.Controls.Add(this.btnForceStop, 2, 3);
            this.tableLayoutPanel5.Controls.Add(this.btnEquipmentInit, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.labelTrayControl, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.btnTrayDown, 2, 4);
            this.tableLayoutPanel5.Controls.Add(this.togSideAlign, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.btnJogHome, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.togFrontAlign, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.togJogEnable, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.btnTrayUp, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.togCalCylinder, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.togHvPower, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.togCalPower, 2, 2);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 210);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 5;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(382, 250);
            this.tableLayoutPanel5.TabIndex = 11;
            // 
            // btnForceStop
            // 
            this.btnForceStop.BackColor = System.Drawing.Color.Silver;
            this.btnForceStop.BackgroundColor = System.Drawing.Color.Silver;
            this.btnForceStop.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnForceStop.BorderRadius = 10;
            this.btnForceStop.BorderSize = 0;
            this.btnForceStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnForceStop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnForceStop.FbOffColor = System.Drawing.Color.Silver;
            this.btnForceStop.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnForceStop.FlatAppearance.BorderSize = 0;
            this.btnForceStop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnForceStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForceStop.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnForceStop.ForeColor = System.Drawing.Color.Black;
            this.btnForceStop.Location = new System.Drawing.Point(257, 155);
            this.btnForceStop.Name = "btnForceStop";
            this.btnForceStop.Size = new System.Drawing.Size(122, 29);
            this.btnForceStop.TabIndex = 6;
            this.btnForceStop.Text = "Force Stop";
            this.btnForceStop.TextColor = System.Drawing.Color.Black;
            this.btnForceStop.UseVisualStyleBackColor = false;
            this.btnForceStop.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnEquipmentInit
            // 
            this.btnEquipmentInit.BackColor = System.Drawing.Color.Silver;
            this.btnEquipmentInit.BackgroundColor = System.Drawing.Color.Silver;
            this.btnEquipmentInit.BorderColor = System.Drawing.Color.DimGray;
            this.btnEquipmentInit.BorderRadius = 0;
            this.btnEquipmentInit.BorderSize = 0;
            this.btnEquipmentInit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEquipmentInit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEquipmentInit.FbOffColor = System.Drawing.Color.Silver;
            this.btnEquipmentInit.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnEquipmentInit.FlatAppearance.BorderSize = 0;
            this.btnEquipmentInit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnEquipmentInit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipmentInit.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEquipmentInit.ForeColor = System.Drawing.Color.Black;
            this.btnEquipmentInit.ImageIndex = 4;
            this.btnEquipmentInit.ImageList = this.imgPlcControl;
            this.btnEquipmentInit.Location = new System.Drawing.Point(3, 94);
            this.btnEquipmentInit.Name = "btnEquipmentInit";
            this.btnEquipmentInit.Size = new System.Drawing.Size(121, 55);
            this.btnEquipmentInit.TabIndex = 12;
            this.btnEquipmentInit.Text = "Initial";
            this.btnEquipmentInit.TextColor = System.Drawing.Color.Black;
            this.btnEquipmentInit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEquipmentInit.UseVisualStyleBackColor = false;
            this.btnEquipmentInit.Visible = false;
            this.btnEquipmentInit.Click += new System.EventHandler(this.Control_CheckedChanged);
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
            this.labelTrayControl.Size = new System.Drawing.Size(376, 24);
            this.labelTrayControl.TabIndex = 18;
            this.labelTrayControl.Text = "Tray Control";
            this.labelTrayControl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btnTrayDown.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayDown.ForeColor = System.Drawing.Color.Black;
            this.btnTrayDown.ImageIndex = 3;
            this.btnTrayDown.ImageList = this.imgPlcControl;
            this.btnTrayDown.Location = new System.Drawing.Point(257, 190);
            this.btnTrayDown.Name = "btnTrayDown";
            this.btnTrayDown.Size = new System.Drawing.Size(122, 57);
            this.btnTrayDown.TabIndex = 1;
            this.btnTrayDown.TextColor = System.Drawing.Color.Black;
            this.btnTrayDown.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrayDown.UseVisualStyleBackColor = false;
            this.btnTrayDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnTrayDown_MouseDown);
            this.btnTrayDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnTrayDown_MouseUp);
            // 
            // togSideAlign
            // 
            this.togSideAlign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togSideAlign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togSideAlign.FbOffColor = System.Drawing.Color.Silver;
            this.togSideAlign.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togSideAlign.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togSideAlign.ForeColor = System.Drawing.Color.Black;
            this.togSideAlign.ImageIndex = 0;
            this.togSideAlign.ImageList = this.imgPlcControl;
            this.togSideAlign.Location = new System.Drawing.Point(3, 33);
            this.togSideAlign.MinimumSize = new System.Drawing.Size(45, 22);
            this.togSideAlign.Name = "togSideAlign";
            this.togSideAlign.OffBackColor = System.Drawing.Color.Silver;
            this.togSideAlign.OffText = "Side Align BWD";
            this.togSideAlign.OffToggleColor = System.Drawing.Color.DimGray;
            this.togSideAlign.OnBackColor = System.Drawing.Color.Silver;
            this.togSideAlign.OnText = "Side Align FWD";
            this.togSideAlign.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togSideAlign.Size = new System.Drawing.Size(121, 55);
            this.togSideAlign.TabIndex = 0;
            this.togSideAlign.ThinButton = true;
            this.togSideAlign.UseRound = false;
            this.togSideAlign.UseText = true;
            this.togSideAlign.UseVisualStyleBackColor = true;
            this.togSideAlign.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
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
            this.btnJogHome.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJogHome.ForeColor = System.Drawing.Color.Black;
            this.btnJogHome.ImageIndex = 4;
            this.btnJogHome.ImageList = this.imgPlcControl;
            this.btnJogHome.Location = new System.Drawing.Point(130, 190);
            this.btnJogHome.Name = "btnJogHome";
            this.btnJogHome.Size = new System.Drawing.Size(121, 57);
            this.btnJogHome.TabIndex = 1;
            this.btnJogHome.TextColor = System.Drawing.Color.Black;
            this.btnJogHome.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnJogHome.UseVisualStyleBackColor = false;
            this.btnJogHome.Click += new System.EventHandler(this.Control_Click);
            // 
            // togFrontAlign
            // 
            this.togFrontAlign.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togFrontAlign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togFrontAlign.FbOffColor = System.Drawing.Color.Silver;
            this.togFrontAlign.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togFrontAlign.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togFrontAlign.ForeColor = System.Drawing.Color.Black;
            this.togFrontAlign.ImageIndex = 1;
            this.togFrontAlign.ImageList = this.imgPlcControl;
            this.togFrontAlign.Location = new System.Drawing.Point(130, 33);
            this.togFrontAlign.MinimumSize = new System.Drawing.Size(45, 22);
            this.togFrontAlign.Name = "togFrontAlign";
            this.togFrontAlign.OffBackColor = System.Drawing.Color.Silver;
            this.togFrontAlign.OffText = "Front Align BWD";
            this.togFrontAlign.OffToggleColor = System.Drawing.Color.DimGray;
            this.togFrontAlign.OnBackColor = System.Drawing.Color.Silver;
            this.togFrontAlign.OnText = "Front Align FWD";
            this.togFrontAlign.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togFrontAlign.Size = new System.Drawing.Size(121, 55);
            this.togFrontAlign.TabIndex = 0;
            this.togFrontAlign.ThinButton = true;
            this.togFrontAlign.UseRound = false;
            this.togFrontAlign.UseText = true;
            this.togFrontAlign.UseVisualStyleBackColor = true;
            this.togFrontAlign.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togJogEnable
            // 
            this.togJogEnable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tableLayoutPanel5.SetColumnSpan(this.togJogEnable, 2);
            this.togJogEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togJogEnable.FbOffColor = System.Drawing.Color.Silver;
            this.togJogEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togJogEnable.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togJogEnable.Location = new System.Drawing.Point(3, 155);
            this.togJogEnable.MinimumSize = new System.Drawing.Size(45, 22);
            this.togJogEnable.Name = "togJogEnable";
            this.togJogEnable.OffBackColor = System.Drawing.Color.Gray;
            this.togJogEnable.OffText = "JOG Disable";
            this.togJogEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.togJogEnable.OnBackColor = System.Drawing.Color.LightSeaGreen;
            this.togJogEnable.OnText = "JOG Enable";
            this.togJogEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.togJogEnable.Size = new System.Drawing.Size(132, 29);
            this.togJogEnable.TabIndex = 0;
            this.togJogEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.togJogEnable.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.togJogEnable.ThinButton = false;
            this.togJogEnable.UseRound = true;
            this.togJogEnable.UseText = true;
            this.togJogEnable.UseVisualStyleBackColor = true;
            this.togJogEnable.Visible = false;
            this.togJogEnable.CheckedChanged += new System.EventHandler(this.togJogEnable_CheckedChanged);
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
            this.btnTrayUp.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUp.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUp.ImageIndex = 11;
            this.btnTrayUp.ImageList = this.imgPlcControl;
            this.btnTrayUp.Location = new System.Drawing.Point(3, 190);
            this.btnTrayUp.Name = "btnTrayUp";
            this.btnTrayUp.Size = new System.Drawing.Size(121, 57);
            this.btnTrayUp.TabIndex = 1;
            this.btnTrayUp.TextColor = System.Drawing.Color.Black;
            this.btnTrayUp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrayUp.UseVisualStyleBackColor = false;
            this.btnTrayUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnTrayUp_MouseDown);
            this.btnTrayUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnTrayUp_MouseUp);
            // 
            // togCalCylinder
            // 
            this.togCalCylinder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togCalCylinder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togCalCylinder.FbOffColor = System.Drawing.Color.Silver;
            this.togCalCylinder.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togCalCylinder.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togCalCylinder.ForeColor = System.Drawing.Color.Black;
            this.togCalCylinder.ImageIndex = 10;
            this.togCalCylinder.ImageList = this.imgPlcControl;
            this.togCalCylinder.Location = new System.Drawing.Point(257, 33);
            this.togCalCylinder.MinimumSize = new System.Drawing.Size(45, 22);
            this.togCalCylinder.Name = "togCalCylinder";
            this.togCalCylinder.OffBackColor = System.Drawing.Color.Silver;
            this.togCalCylinder.OffText = "Cal. Cylinder BWD";
            this.togCalCylinder.OffToggleColor = System.Drawing.Color.DimGray;
            this.togCalCylinder.OnBackColor = System.Drawing.Color.Silver;
            this.togCalCylinder.OnText = "Cal. Cylinder FWD";
            this.togCalCylinder.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togCalCylinder.Size = new System.Drawing.Size(122, 55);
            this.togCalCylinder.TabIndex = 0;
            this.togCalCylinder.ThinButton = true;
            this.togCalCylinder.UseRound = false;
            this.togCalCylinder.UseText = true;
            this.togCalCylinder.UseVisualStyleBackColor = true;
            this.togCalCylinder.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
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
            this.togHvPower.Location = new System.Drawing.Point(130, 94);
            this.togHvPower.MinimumSize = new System.Drawing.Size(45, 22);
            this.togHvPower.Name = "togHvPower";
            this.togHvPower.OffBackColor = System.Drawing.Color.Silver;
            this.togHvPower.OffText = "Inverter Off";
            this.togHvPower.OffToggleColor = System.Drawing.Color.DimGray;
            this.togHvPower.OnBackColor = System.Drawing.Color.Silver;
            this.togHvPower.OnText = "Inverter On";
            this.togHvPower.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togHvPower.Size = new System.Drawing.Size(121, 55);
            this.togHvPower.TabIndex = 0;
            this.togHvPower.ThinButton = true;
            this.togHvPower.UseRound = false;
            this.togHvPower.UseText = true;
            this.togHvPower.UseVisualStyleBackColor = true;
            this.togHvPower.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togCalPower
            // 
            this.togCalPower.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togCalPower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togCalPower.FbOffColor = System.Drawing.Color.Silver;
            this.togCalPower.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togCalPower.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togCalPower.ForeColor = System.Drawing.Color.Black;
            this.togCalPower.ImageIndex = 6;
            this.togCalPower.ImageList = this.imgPlcControl;
            this.togCalPower.Location = new System.Drawing.Point(257, 94);
            this.togCalPower.MinimumSize = new System.Drawing.Size(45, 22);
            this.togCalPower.Name = "togCalPower";
            this.togCalPower.OffBackColor = System.Drawing.Color.Silver;
            this.togCalPower.OffText = "Cal. Off";
            this.togCalPower.OffToggleColor = System.Drawing.Color.DimGray;
            this.togCalPower.OnBackColor = System.Drawing.Color.Silver;
            this.togCalPower.OnText = "Cal. On";
            this.togCalPower.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togCalPower.Size = new System.Drawing.Size(122, 55);
            this.togCalPower.TabIndex = 0;
            this.togCalPower.ThinButton = true;
            this.togCalPower.UseRound = false;
            this.togCalPower.UseText = true;
            this.togCalPower.UseVisualStyleBackColor = true;
            this.togCalPower.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel8.ColumnCount = 3;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel8.Controls.Add(this.dgvVacOffset, 0, 1);
            this.tableLayoutPanel8.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.btnVacOffsetWrite, 2, 2);
            this.tableLayoutPanel8.Controls.Add(this.btnVacOffsetRead, 2, 1);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(0, 980);
            this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 3;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(382, 220);
            this.tableLayoutPanel8.TabIndex = 11;
            // 
            // dgvVacOffset
            // 
            this.dgvVacOffset.AllowUserToAddRows = false;
            this.dgvVacOffset.AllowUserToDeleteRows = false;
            this.dgvVacOffset.AllowUserToResizeColumns = false;
            this.dgvVacOffset.AllowUserToResizeRows = false;
            this.dgvVacOffset.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVacOffset.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvVacOffset.ColumnHeadersHeight = 26;
            this.dgvVacOffset.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvVacOffset.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVacuumRange,
            this.colVacSvr,
            this.colVacSmc1,
            this.colVacSmc2,
            this.colVacSmc3});
            this.tableLayoutPanel8.SetColumnSpan(this.dgvVacOffset, 2);
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvVacOffset.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvVacOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvVacOffset.Location = new System.Drawing.Point(3, 33);
            this.dgvVacOffset.MultiSelect = false;
            this.dgvVacOffset.Name = "dgvVacOffset";
            this.dgvVacOffset.RowHeadersVisible = false;
            this.dgvVacOffset.RowHeadersWidth = 62;
            this.tableLayoutPanel8.SetRowSpan(this.dgvVacOffset, 2);
            this.dgvVacOffset.RowTemplate.Height = 23;
            this.dgvVacOffset.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvVacOffset.Size = new System.Drawing.Size(316, 184);
            this.dgvVacOffset.TabIndex = 13;
            // 
            // colVacuumRange
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Silver;
            this.colVacuumRange.DefaultCellStyle = dataGridViewCellStyle3;
            this.colVacuumRange.HeaderText = "Range(kPa)";
            this.colVacuumRange.MinimumWidth = 8;
            this.colVacuumRange.Name = "colVacuumRange";
            this.colVacuumRange.ReadOnly = true;
            this.colVacuumRange.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colVacuumRange.Width = 90;
            // 
            // colVacSvr
            // 
            this.colVacSvr.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colVacSvr.HeaderText = "SVR";
            this.colVacSvr.MinimumWidth = 8;
            this.colVacSvr.Name = "colVacSvr";
            this.colVacSvr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVacSmc1
            // 
            this.colVacSmc1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colVacSmc1.HeaderText = "SMC1";
            this.colVacSmc1.MinimumWidth = 8;
            this.colVacSmc1.Name = "colVacSmc1";
            this.colVacSmc1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVacSmc1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVacSmc2
            // 
            this.colVacSmc2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colVacSmc2.HeaderText = "SMC2";
            this.colVacSmc2.MinimumWidth = 8;
            this.colVacSmc2.Name = "colVacSmc2";
            this.colVacSmc2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVacSmc3
            // 
            this.colVacSmc3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colVacSmc3.HeaderText = "SMC3";
            this.colVacSmc3.MinimumWidth = 8;
            this.colVacSmc3.Name = "colVacSmc3";
            this.colVacSmc3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel8.SetColumnSpan(this.label2, 3);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 3);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(376, 24);
            this.label2.TabIndex = 18;
            this.label2.Text = "Vacuum Setting";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnVacOffsetWrite
            // 
            this.btnVacOffsetWrite.BackColor = System.Drawing.Color.Silver;
            this.btnVacOffsetWrite.BackgroundColor = System.Drawing.Color.Silver;
            this.btnVacOffsetWrite.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnVacOffsetWrite.BorderRadius = 10;
            this.btnVacOffsetWrite.BorderSize = 0;
            this.btnVacOffsetWrite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVacOffsetWrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVacOffsetWrite.FbOffColor = System.Drawing.Color.Silver;
            this.btnVacOffsetWrite.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnVacOffsetWrite.FlatAppearance.BorderSize = 0;
            this.btnVacOffsetWrite.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnVacOffsetWrite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVacOffsetWrite.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVacOffsetWrite.ForeColor = System.Drawing.Color.Black;
            this.btnVacOffsetWrite.Location = new System.Drawing.Point(325, 128);
            this.btnVacOffsetWrite.Name = "btnVacOffsetWrite";
            this.btnVacOffsetWrite.Size = new System.Drawing.Size(54, 89);
            this.btnVacOffsetWrite.TabIndex = 11;
            this.btnVacOffsetWrite.Text = "Set";
            this.btnVacOffsetWrite.TextColor = System.Drawing.Color.Black;
            this.btnVacOffsetWrite.UseVisualStyleBackColor = false;
            this.btnVacOffsetWrite.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnVacOffsetRead
            // 
            this.btnVacOffsetRead.BackColor = System.Drawing.Color.Silver;
            this.btnVacOffsetRead.BackgroundColor = System.Drawing.Color.Silver;
            this.btnVacOffsetRead.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnVacOffsetRead.BorderRadius = 10;
            this.btnVacOffsetRead.BorderSize = 0;
            this.btnVacOffsetRead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVacOffsetRead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVacOffsetRead.FbOffColor = System.Drawing.Color.Silver;
            this.btnVacOffsetRead.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnVacOffsetRead.FlatAppearance.BorderSize = 0;
            this.btnVacOffsetRead.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnVacOffsetRead.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVacOffsetRead.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVacOffsetRead.ForeColor = System.Drawing.Color.Black;
            this.btnVacOffsetRead.Location = new System.Drawing.Point(325, 33);
            this.btnVacOffsetRead.Name = "btnVacOffsetRead";
            this.btnVacOffsetRead.Size = new System.Drawing.Size(54, 89);
            this.btnVacOffsetRead.TabIndex = 11;
            this.btnVacOffsetRead.Text = "Get";
            this.btnVacOffsetRead.TextColor = System.Drawing.Color.Black;
            this.btnVacOffsetRead.UseVisualStyleBackColor = false;
            this.btnVacOffsetRead.Click += new System.EventHandler(this.Control_Click);
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel6.ColumnCount = 3;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel6.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.togVacuumLane1, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.btnServoValueV, 2, 4);
            this.tableLayoutPanel6.Controls.Add(this.togVacuumLane2, 1, 2);
            this.tableLayoutPanel6.Controls.Add(this.btnServoValueP, 2, 3);
            this.tableLayoutPanel6.Controls.Add(this.togVacuumLane3, 2, 2);
            this.tableLayoutPanel6.Controls.Add(this.bcLabel13, 0, 4);
            this.tableLayoutPanel6.Controls.Add(this.bcLabel14, 0, 3);
            this.tableLayoutPanel6.Controls.Add(this.txtServoValueP, 1, 3);
            this.tableLayoutPanel6.Controls.Add(this.txtServoValueV, 1, 4);
            this.tableLayoutPanel6.Controls.Add(this.togMainVacuum, 0, 1);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 460);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 5;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(382, 250);
            this.tableLayoutPanel6.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel6.SetColumnSpan(this.label1, 3);
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(376, 24);
            this.label1.TabIndex = 18;
            this.label1.Text = "Vacuum Control";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // togVacuumLane1
            // 
            this.togVacuumLane1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togVacuumLane1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togVacuumLane1.FbOffColor = System.Drawing.Color.Silver;
            this.togVacuumLane1.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togVacuumLane1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togVacuumLane1.ForeColor = System.Drawing.Color.Black;
            this.togVacuumLane1.ImageIndex = 12;
            this.togVacuumLane1.ImageList = this.imgPlcControl;
            this.togVacuumLane1.Location = new System.Drawing.Point(3, 108);
            this.togVacuumLane1.MinimumSize = new System.Drawing.Size(45, 22);
            this.togVacuumLane1.Name = "togVacuumLane1";
            this.togVacuumLane1.OffBackColor = System.Drawing.Color.Silver;
            this.togVacuumLane1.OffText = "Lane1 Close";
            this.togVacuumLane1.OffToggleColor = System.Drawing.Color.DimGray;
            this.togVacuumLane1.OnBackColor = System.Drawing.Color.Silver;
            this.togVacuumLane1.OnText = "Lane1 Open";
            this.togVacuumLane1.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togVacuumLane1.Size = new System.Drawing.Size(121, 69);
            this.togVacuumLane1.TabIndex = 0;
            this.togVacuumLane1.ThinButton = true;
            this.togVacuumLane1.UseRound = false;
            this.togVacuumLane1.UseText = true;
            this.togVacuumLane1.UseVisualStyleBackColor = true;
            this.togVacuumLane1.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // btnServoValueV
            // 
            this.btnServoValueV.BackColor = System.Drawing.Color.Silver;
            this.btnServoValueV.BackgroundColor = System.Drawing.Color.Silver;
            this.btnServoValueV.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnServoValueV.BorderRadius = 10;
            this.btnServoValueV.BorderSize = 0;
            this.btnServoValueV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServoValueV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServoValueV.FbOffColor = System.Drawing.Color.Silver;
            this.btnServoValueV.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnServoValueV.FlatAppearance.BorderSize = 0;
            this.btnServoValueV.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnServoValueV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServoValueV.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoValueV.ForeColor = System.Drawing.Color.Black;
            this.btnServoValueV.Location = new System.Drawing.Point(257, 218);
            this.btnServoValueV.Name = "btnServoValueV";
            this.btnServoValueV.Size = new System.Drawing.Size(122, 29);
            this.btnServoValueV.TabIndex = 11;
            this.btnServoValueV.Text = "Set";
            this.btnServoValueV.TextColor = System.Drawing.Color.Black;
            this.btnServoValueV.UseVisualStyleBackColor = false;
            this.btnServoValueV.Click += new System.EventHandler(this.Control_Click);
            // 
            // togVacuumLane2
            // 
            this.togVacuumLane2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togVacuumLane2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togVacuumLane2.FbOffColor = System.Drawing.Color.Silver;
            this.togVacuumLane2.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togVacuumLane2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togVacuumLane2.ForeColor = System.Drawing.Color.Black;
            this.togVacuumLane2.ImageIndex = 12;
            this.togVacuumLane2.ImageList = this.imgPlcControl;
            this.togVacuumLane2.Location = new System.Drawing.Point(130, 108);
            this.togVacuumLane2.MinimumSize = new System.Drawing.Size(45, 22);
            this.togVacuumLane2.Name = "togVacuumLane2";
            this.togVacuumLane2.OffBackColor = System.Drawing.Color.Silver;
            this.togVacuumLane2.OffText = "Lane2 Close";
            this.togVacuumLane2.OffToggleColor = System.Drawing.Color.DimGray;
            this.togVacuumLane2.OnBackColor = System.Drawing.Color.Silver;
            this.togVacuumLane2.OnText = "Lane2 Open";
            this.togVacuumLane2.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togVacuumLane2.Size = new System.Drawing.Size(121, 69);
            this.togVacuumLane2.TabIndex = 0;
            this.togVacuumLane2.ThinButton = true;
            this.togVacuumLane2.UseRound = false;
            this.togVacuumLane2.UseText = true;
            this.togVacuumLane2.UseVisualStyleBackColor = true;
            this.togVacuumLane2.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // btnServoValueP
            // 
            this.btnServoValueP.BackColor = System.Drawing.Color.Silver;
            this.btnServoValueP.BackgroundColor = System.Drawing.Color.Silver;
            this.btnServoValueP.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnServoValueP.BorderRadius = 10;
            this.btnServoValueP.BorderSize = 0;
            this.btnServoValueP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnServoValueP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServoValueP.FbOffColor = System.Drawing.Color.Silver;
            this.btnServoValueP.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnServoValueP.FlatAppearance.BorderSize = 0;
            this.btnServoValueP.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnServoValueP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServoValueP.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnServoValueP.ForeColor = System.Drawing.Color.Black;
            this.btnServoValueP.Location = new System.Drawing.Point(257, 183);
            this.btnServoValueP.Name = "btnServoValueP";
            this.btnServoValueP.Size = new System.Drawing.Size(122, 29);
            this.btnServoValueP.TabIndex = 12;
            this.btnServoValueP.Text = "Set";
            this.btnServoValueP.TextColor = System.Drawing.Color.Black;
            this.btnServoValueP.UseVisualStyleBackColor = false;
            this.btnServoValueP.Click += new System.EventHandler(this.Control_Click);
            // 
            // togVacuumLane3
            // 
            this.togVacuumLane3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togVacuumLane3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togVacuumLane3.FbOffColor = System.Drawing.Color.Silver;
            this.togVacuumLane3.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togVacuumLane3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togVacuumLane3.ForeColor = System.Drawing.Color.Black;
            this.togVacuumLane3.ImageIndex = 12;
            this.togVacuumLane3.ImageList = this.imgPlcControl;
            this.togVacuumLane3.Location = new System.Drawing.Point(257, 108);
            this.togVacuumLane3.MinimumSize = new System.Drawing.Size(45, 22);
            this.togVacuumLane3.Name = "togVacuumLane3";
            this.togVacuumLane3.OffBackColor = System.Drawing.Color.Silver;
            this.togVacuumLane3.OffText = "Lane3 Close";
            this.togVacuumLane3.OffToggleColor = System.Drawing.Color.DimGray;
            this.togVacuumLane3.OnBackColor = System.Drawing.Color.Silver;
            this.togVacuumLane3.OnText = "Lane3 Open";
            this.togVacuumLane3.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togVacuumLane3.Size = new System.Drawing.Size(122, 69);
            this.togVacuumLane3.TabIndex = 0;
            this.togVacuumLane3.ThinButton = true;
            this.togVacuumLane3.UseRound = false;
            this.togVacuumLane3.UseText = true;
            this.togVacuumLane3.UseVisualStyleBackColor = true;
            this.togVacuumLane3.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // bcLabel13
            // 
            this.bcLabel13.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel13.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel13.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel13.BorderRadius = 5;
            this.bcLabel13.BorderSize = 0;
            this.bcLabel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel13.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel13.ForeColor = System.Drawing.Color.Black;
            this.bcLabel13.Location = new System.Drawing.Point(3, 218);
            this.bcLabel13.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel13.Name = "bcLabel13";
            this.bcLabel13.Size = new System.Drawing.Size(121, 29);
            this.bcLabel13.TabIndex = 7;
            this.bcLabel13.Text = "Servo Value(mV)";
            this.bcLabel13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel13.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel14
            // 
            this.bcLabel14.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel14.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel14.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel14.BorderRadius = 4;
            this.bcLabel14.BorderSize = 0;
            this.bcLabel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel14.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel14.ForeColor = System.Drawing.Color.Black;
            this.bcLabel14.Location = new System.Drawing.Point(3, 183);
            this.bcLabel14.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel14.Name = "bcLabel14";
            this.bcLabel14.Size = new System.Drawing.Size(121, 29);
            this.bcLabel14.TabIndex = 8;
            this.bcLabel14.Text = "Servo Value(kPa)";
            this.bcLabel14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel14.TextColor = System.Drawing.Color.Black;
            // 
            // txtServoValueP
            // 
            this.txtServoValueP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServoValueP.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServoValueP.Location = new System.Drawing.Point(130, 183);
            this.txtServoValueP.Name = "txtServoValueP";
            this.txtServoValueP.Size = new System.Drawing.Size(121, 23);
            this.txtServoValueP.TabIndex = 19;
            // 
            // txtServoValueV
            // 
            this.txtServoValueV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServoValueV.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServoValueV.Location = new System.Drawing.Point(130, 218);
            this.txtServoValueV.Name = "txtServoValueV";
            this.txtServoValueV.Size = new System.Drawing.Size(121, 23);
            this.txtServoValueV.TabIndex = 19;
            // 
            // togMainVacuum
            // 
            this.togMainVacuum.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togMainVacuum.FbOffColor = System.Drawing.Color.Silver;
            this.togMainVacuum.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togMainVacuum.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togMainVacuum.ForeColor = System.Drawing.Color.Black;
            this.togMainVacuum.ImageIndex = 18;
            this.togMainVacuum.ImageList = this.imgPlcControl;
            this.togMainVacuum.Location = new System.Drawing.Point(3, 33);
            this.togMainVacuum.MinimumSize = new System.Drawing.Size(45, 22);
            this.togMainVacuum.Name = "togMainVacuum";
            this.togMainVacuum.OffBackColor = System.Drawing.Color.Silver;
            this.togMainVacuum.OffText = "Main Close";
            this.togMainVacuum.OffToggleColor = System.Drawing.Color.DimGray;
            this.togMainVacuum.OnBackColor = System.Drawing.Color.Silver;
            this.togMainVacuum.OnText = "Main Open";
            this.togMainVacuum.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togMainVacuum.Size = new System.Drawing.Size(118, 69);
            this.togMainVacuum.TabIndex = 0;
            this.togMainVacuum.ThinButton = true;
            this.togMainVacuum.UseRound = false;
            this.togMainVacuum.UseText = true;
            this.togMainVacuum.UseVisualStyleBackColor = true;
            this.togMainVacuum.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel10.ColumnCount = 3;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel10.Controls.Add(this.togShutter, 2, 1);
            this.tableLayoutPanel10.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.togDamper, 2, 2);
            this.tableLayoutPanel10.Controls.Add(this.togDoorCenter2, 1, 1);
            this.tableLayoutPanel10.Controls.Add(this.togDoorCenter1, 0, 1);
            this.tableLayoutPanel10.Controls.Add(this.togDoorOutlet, 1, 2);
            this.tableLayoutPanel10.Controls.Add(this.togDoorInlet, 0, 2);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(0, 810);
            this.tableLayoutPanel10.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 3;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(382, 170);
            this.tableLayoutPanel10.TabIndex = 11;
            // 
            // togShutter
            // 
            this.togShutter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togShutter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togShutter.FbOffColor = System.Drawing.Color.Silver;
            this.togShutter.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togShutter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togShutter.ForeColor = System.Drawing.Color.Black;
            this.togShutter.ImageIndex = 15;
            this.togShutter.ImageList = this.imgPlcControl;
            this.togShutter.Location = new System.Drawing.Point(257, 33);
            this.togShutter.MinimumSize = new System.Drawing.Size(45, 22);
            this.togShutter.Name = "togShutter";
            this.togShutter.OffBackColor = System.Drawing.Color.Silver;
            this.togShutter.OffText = "Shutter Close";
            this.togShutter.OffToggleColor = System.Drawing.Color.DimGray;
            this.togShutter.OnBackColor = System.Drawing.Color.Silver;
            this.togShutter.OnText = "Shutter Open";
            this.togShutter.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togShutter.Size = new System.Drawing.Size(122, 64);
            this.togShutter.TabIndex = 0;
            this.togShutter.ThinButton = true;
            this.togShutter.UseRound = false;
            this.togShutter.UseText = true;
            this.togShutter.UseVisualStyleBackColor = true;
            this.togShutter.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel10.SetColumnSpan(this.label6, 3);
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(3, 3);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(376, 24);
            this.label6.TabIndex = 18;
            this.label6.Text = "Door Control";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // togDamper
            // 
            this.togDamper.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDamper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDamper.FbOffColor = System.Drawing.Color.Silver;
            this.togDamper.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDamper.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDamper.ForeColor = System.Drawing.Color.Black;
            this.togDamper.ImageIndex = 14;
            this.togDamper.ImageList = this.imgPlcControl;
            this.togDamper.Location = new System.Drawing.Point(257, 103);
            this.togDamper.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDamper.Name = "togDamper";
            this.togDamper.OffBackColor = System.Drawing.Color.Silver;
            this.togDamper.OffText = "Damper Close";
            this.togDamper.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDamper.OnBackColor = System.Drawing.Color.Silver;
            this.togDamper.OnText = "Damper Open";
            this.togDamper.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDamper.Size = new System.Drawing.Size(122, 64);
            this.togDamper.TabIndex = 0;
            this.togDamper.ThinButton = true;
            this.togDamper.UseRound = false;
            this.togDamper.UseText = true;
            this.togDamper.UseVisualStyleBackColor = true;
            this.togDamper.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togDoorCenter2
            // 
            this.togDoorCenter2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDoorCenter2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDoorCenter2.FbOffColor = System.Drawing.Color.Silver;
            this.togDoorCenter2.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDoorCenter2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDoorCenter2.ForeColor = System.Drawing.Color.Black;
            this.togDoorCenter2.ImageIndex = 16;
            this.togDoorCenter2.ImageList = this.imgPlcControl;
            this.togDoorCenter2.Location = new System.Drawing.Point(130, 33);
            this.togDoorCenter2.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDoorCenter2.Name = "togDoorCenter2";
            this.togDoorCenter2.OffBackColor = System.Drawing.Color.Silver;
            this.togDoorCenter2.OffText = "Center Door2 Open";
            this.togDoorCenter2.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDoorCenter2.OnBackColor = System.Drawing.Color.Silver;
            this.togDoorCenter2.OnText = "Center Door2 Close";
            this.togDoorCenter2.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDoorCenter2.Size = new System.Drawing.Size(121, 64);
            this.togDoorCenter2.TabIndex = 0;
            this.togDoorCenter2.ThinButton = true;
            this.togDoorCenter2.UseRound = false;
            this.togDoorCenter2.UseText = true;
            this.togDoorCenter2.UseVisualStyleBackColor = true;
            this.togDoorCenter2.Visible = false;
            this.togDoorCenter2.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togDoorCenter1
            // 
            this.togDoorCenter1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDoorCenter1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDoorCenter1.FbOffColor = System.Drawing.Color.Silver;
            this.togDoorCenter1.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDoorCenter1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDoorCenter1.ForeColor = System.Drawing.Color.Black;
            this.togDoorCenter1.ImageIndex = 16;
            this.togDoorCenter1.ImageList = this.imgPlcControl;
            this.togDoorCenter1.Location = new System.Drawing.Point(3, 33);
            this.togDoorCenter1.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDoorCenter1.Name = "togDoorCenter1";
            this.togDoorCenter1.OffBackColor = System.Drawing.Color.Silver;
            this.togDoorCenter1.OffText = "Center Door Open";
            this.togDoorCenter1.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDoorCenter1.OnBackColor = System.Drawing.Color.Silver;
            this.togDoorCenter1.OnText = "Center Door Close";
            this.togDoorCenter1.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDoorCenter1.Size = new System.Drawing.Size(121, 64);
            this.togDoorCenter1.TabIndex = 0;
            this.togDoorCenter1.ThinButton = true;
            this.togDoorCenter1.UseRound = false;
            this.togDoorCenter1.UseText = true;
            this.togDoorCenter1.UseVisualStyleBackColor = true;
            this.togDoorCenter1.Visible = false;
            this.togDoorCenter1.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togDoorOutlet
            // 
            this.togDoorOutlet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDoorOutlet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDoorOutlet.FbOffColor = System.Drawing.Color.Silver;
            this.togDoorOutlet.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDoorOutlet.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDoorOutlet.ForeColor = System.Drawing.Color.Black;
            this.togDoorOutlet.ImageIndex = 17;
            this.togDoorOutlet.ImageList = this.imgPlcControl;
            this.togDoorOutlet.Location = new System.Drawing.Point(130, 103);
            this.togDoorOutlet.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDoorOutlet.Name = "togDoorOutlet";
            this.togDoorOutlet.OffBackColor = System.Drawing.Color.Silver;
            this.togDoorOutlet.OffText = "Outlet Door Open";
            this.togDoorOutlet.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDoorOutlet.OnBackColor = System.Drawing.Color.Silver;
            this.togDoorOutlet.OnText = "Outlet Door Close";
            this.togDoorOutlet.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDoorOutlet.Size = new System.Drawing.Size(121, 64);
            this.togDoorOutlet.TabIndex = 0;
            this.togDoorOutlet.ThinButton = true;
            this.togDoorOutlet.UseRound = false;
            this.togDoorOutlet.UseText = true;
            this.togDoorOutlet.UseVisualStyleBackColor = true;
            this.togDoorOutlet.Visible = false;
            this.togDoorOutlet.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togDoorInlet
            // 
            this.togDoorInlet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togDoorInlet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togDoorInlet.FbOffColor = System.Drawing.Color.Silver;
            this.togDoorInlet.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togDoorInlet.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togDoorInlet.ForeColor = System.Drawing.Color.Black;
            this.togDoorInlet.ImageIndex = 17;
            this.togDoorInlet.ImageList = this.imgPlcControl;
            this.togDoorInlet.Location = new System.Drawing.Point(3, 103);
            this.togDoorInlet.MinimumSize = new System.Drawing.Size(45, 22);
            this.togDoorInlet.Name = "togDoorInlet";
            this.togDoorInlet.OffBackColor = System.Drawing.Color.Silver;
            this.togDoorInlet.OffText = "Side Door Open";
            this.togDoorInlet.OffToggleColor = System.Drawing.Color.DimGray;
            this.togDoorInlet.OnBackColor = System.Drawing.Color.Silver;
            this.togDoorInlet.OnText = "Side Door Close";
            this.togDoorInlet.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togDoorInlet.Size = new System.Drawing.Size(121, 64);
            this.togDoorInlet.TabIndex = 0;
            this.togDoorInlet.ThinButton = true;
            this.togDoorInlet.UseRound = false;
            this.togDoorInlet.UseText = true;
            this.togDoorInlet.UseVisualStyleBackColor = true;
            this.togDoorInlet.Visible = false;
            this.togDoorInlet.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.togVentLane1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.togVentLane2, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.togVentLane3, 2, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 710);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(382, 100);
            this.tableLayoutPanel1.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel1.SetColumnSpan(this.label4, 3);
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 3);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(376, 24);
            this.label4.TabIndex = 18;
            this.label4.Text = "Vent Control";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // togVentLane1
            // 
            this.togVentLane1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togVentLane1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togVentLane1.FbOffColor = System.Drawing.Color.Silver;
            this.togVentLane1.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togVentLane1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togVentLane1.ForeColor = System.Drawing.Color.Black;
            this.togVentLane1.ImageIndex = 19;
            this.togVentLane1.ImageList = this.imgPlcControl;
            this.togVentLane1.Location = new System.Drawing.Point(3, 33);
            this.togVentLane1.MinimumSize = new System.Drawing.Size(45, 22);
            this.togVentLane1.Name = "togVentLane1";
            this.togVentLane1.OffBackColor = System.Drawing.Color.Silver;
            this.togVentLane1.OffText = "Lane1 Close";
            this.togVentLane1.OffToggleColor = System.Drawing.Color.DimGray;
            this.togVentLane1.OnBackColor = System.Drawing.Color.Silver;
            this.togVentLane1.OnText = "Lane1 Open";
            this.togVentLane1.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togVentLane1.Size = new System.Drawing.Size(121, 64);
            this.togVentLane1.TabIndex = 0;
            this.togVentLane1.ThinButton = true;
            this.togVentLane1.UseRound = false;
            this.togVentLane1.UseText = true;
            this.togVentLane1.UseVisualStyleBackColor = true;
            this.togVentLane1.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togVentLane2
            // 
            this.togVentLane2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togVentLane2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togVentLane2.FbOffColor = System.Drawing.Color.Silver;
            this.togVentLane2.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togVentLane2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togVentLane2.ForeColor = System.Drawing.Color.Black;
            this.togVentLane2.ImageIndex = 19;
            this.togVentLane2.ImageList = this.imgPlcControl;
            this.togVentLane2.Location = new System.Drawing.Point(130, 33);
            this.togVentLane2.MinimumSize = new System.Drawing.Size(45, 22);
            this.togVentLane2.Name = "togVentLane2";
            this.togVentLane2.OffBackColor = System.Drawing.Color.Silver;
            this.togVentLane2.OffText = "Lane2 Close";
            this.togVentLane2.OffToggleColor = System.Drawing.Color.DimGray;
            this.togVentLane2.OnBackColor = System.Drawing.Color.Silver;
            this.togVentLane2.OnText = "Lane2 Open";
            this.togVentLane2.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togVentLane2.Size = new System.Drawing.Size(121, 64);
            this.togVentLane2.TabIndex = 0;
            this.togVentLane2.ThinButton = true;
            this.togVentLane2.UseRound = false;
            this.togVentLane2.UseText = true;
            this.togVentLane2.UseVisualStyleBackColor = true;
            this.togVentLane2.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // togVentLane3
            // 
            this.togVentLane3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.togVentLane3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.togVentLane3.FbOffColor = System.Drawing.Color.Silver;
            this.togVentLane3.FbOnColor = System.Drawing.Color.LimeGreen;
            this.togVentLane3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.togVentLane3.ForeColor = System.Drawing.Color.Black;
            this.togVentLane3.ImageIndex = 19;
            this.togVentLane3.ImageList = this.imgPlcControl;
            this.togVentLane3.Location = new System.Drawing.Point(257, 33);
            this.togVentLane3.MinimumSize = new System.Drawing.Size(45, 22);
            this.togVentLane3.Name = "togVentLane3";
            this.togVentLane3.OffBackColor = System.Drawing.Color.Silver;
            this.togVentLane3.OffText = "Lane3 Close";
            this.togVentLane3.OffToggleColor = System.Drawing.Color.DimGray;
            this.togVentLane3.OnBackColor = System.Drawing.Color.Silver;
            this.togVentLane3.OnText = "Lane3 Open";
            this.togVentLane3.OnToggleColor = System.Drawing.Color.LightSeaGreen;
            this.togVentLane3.Size = new System.Drawing.Size(122, 64);
            this.togVentLane3.TabIndex = 0;
            this.togVentLane3.ThinButton = true;
            this.togVentLane3.UseRound = false;
            this.togVentLane3.UseText = true;
            this.togVentLane3.UseVisualStyleBackColor = true;
            this.togVentLane3.CheckedChanged += new System.EventHandler(this.Control_CheckedChanged);
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel9.ColumnCount = 3;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableLayoutPanel9.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel9.Controls.Add(this.btnCylSpdMan, 2, 8);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel3, 0, 1);
            this.tableLayoutPanel9.Controls.Add(this.btnCylSpdProd, 2, 7);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel4, 0, 2);
            this.tableLayoutPanel9.Controls.Add(this.txtCylSpdMan, 1, 8);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel6, 0, 7);
            this.tableLayoutPanel9.Controls.Add(this.btnTrayUpPos1, 2, 2);
            this.tableLayoutPanel9.Controls.Add(this.txtCylSpdProd, 1, 7);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel7, 0, 8);
            this.tableLayoutPanel9.Controls.Add(this.txtTrayDownPos, 1, 1);
            this.tableLayoutPanel9.Controls.Add(this.btnTrayDownPos, 2, 1);
            this.tableLayoutPanel9.Controls.Add(this.txtTrayUpPos1, 1, 2);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel1, 0, 3);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel2, 0, 4);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel16, 0, 5);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel17, 0, 6);
            this.tableLayoutPanel9.Controls.Add(this.txtTrayUpPos2, 1, 3);
            this.tableLayoutPanel9.Controls.Add(this.txtTrayUpPos3, 1, 4);
            this.tableLayoutPanel9.Controls.Add(this.txtTrayUpPos4, 1, 5);
            this.tableLayoutPanel9.Controls.Add(this.txtTrayUpPos5, 1, 6);
            this.tableLayoutPanel9.Controls.Add(this.btnTrayUpPos2, 2, 3);
            this.tableLayoutPanel9.Controls.Add(this.btnTrayUpPos3, 2, 4);
            this.tableLayoutPanel9.Controls.Add(this.btnTrayUpPos4, 2, 5);
            this.tableLayoutPanel9.Controls.Add(this.btnTrayUpPos5, 2, 6);
            this.tableLayoutPanel9.Controls.Add(this.bcLabel18, 0, 9);
            this.tableLayoutPanel9.Controls.Add(this.txtVelocity, 1, 9);
            this.tableLayoutPanel9.Controls.Add(this.btnVelocity, 2, 9);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(0, 1200);
            this.tableLayoutPanel9.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 10;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(382, 320);
            this.tableLayoutPanel9.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.LightSeaGreen;
            this.tableLayoutPanel9.SetColumnSpan(this.label5, 3);
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(3, 3);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(376, 24);
            this.label5.TabIndex = 18;
            this.label5.Text = "JigSetting";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btnCylSpdMan.Location = new System.Drawing.Point(300, 257);
            this.btnCylSpdMan.Name = "btnCylSpdMan";
            this.btnCylSpdMan.Size = new System.Drawing.Size(79, 26);
            this.btnCylSpdMan.TabIndex = 6;
            this.btnCylSpdMan.Text = "Set";
            this.btnCylSpdMan.TextColor = System.Drawing.Color.Black;
            this.btnCylSpdMan.UseVisualStyleBackColor = false;
            this.btnCylSpdMan.Click += new System.EventHandler(this.Control_Click);
            // 
            // bcLabel3
            // 
            this.bcLabel3.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel3.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel3.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel3.BorderRadius = 5;
            this.bcLabel3.BorderSize = 0;
            this.bcLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel3.ForeColor = System.Drawing.Color.Black;
            this.bcLabel3.Location = new System.Drawing.Point(3, 33);
            this.bcLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel3.Name = "bcLabel3";
            this.bcLabel3.Size = new System.Drawing.Size(227, 26);
            this.bcLabel3.TabIndex = 3;
            this.bcLabel3.Text = "Tray Down Position(mm)";
            this.bcLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel3.TextColor = System.Drawing.Color.Black;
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
            this.btnCylSpdProd.Location = new System.Drawing.Point(300, 225);
            this.btnCylSpdProd.Name = "btnCylSpdProd";
            this.btnCylSpdProd.Size = new System.Drawing.Size(79, 26);
            this.btnCylSpdProd.TabIndex = 6;
            this.btnCylSpdProd.Text = "Set";
            this.btnCylSpdProd.TextColor = System.Drawing.Color.Black;
            this.btnCylSpdProd.UseVisualStyleBackColor = false;
            this.btnCylSpdProd.Click += new System.EventHandler(this.Control_Click);
            // 
            // bcLabel4
            // 
            this.bcLabel4.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel4.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel4.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel4.BorderRadius = 5;
            this.bcLabel4.BorderSize = 0;
            this.bcLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel4.ForeColor = System.Drawing.Color.Black;
            this.bcLabel4.Location = new System.Drawing.Point(3, 65);
            this.bcLabel4.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel4.Name = "bcLabel4";
            this.bcLabel4.Size = new System.Drawing.Size(227, 26);
            this.bcLabel4.TabIndex = 3;
            this.bcLabel4.Text = "Tray Up Position1(mm)";
            this.bcLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel4.TextColor = System.Drawing.Color.Black;
            // 
            // txtCylSpdMan
            // 
            this.txtCylSpdMan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCylSpdMan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCylSpdMan.ForeColor = System.Drawing.Color.DimGray;
            this.txtCylSpdMan.Location = new System.Drawing.Point(236, 257);
            this.txtCylSpdMan.Name = "txtCylSpdMan";
            this.txtCylSpdMan.Size = new System.Drawing.Size(58, 23);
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
            this.bcLabel6.Location = new System.Drawing.Point(3, 225);
            this.bcLabel6.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel6.Name = "bcLabel6";
            this.bcLabel6.Size = new System.Drawing.Size(227, 26);
            this.bcLabel6.TabIndex = 3;
            this.bcLabel6.Text = "Jog Speed(0~10mm/sec)";
            this.bcLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel6.TextColor = System.Drawing.Color.Black;
            // 
            // btnTrayUpPos1
            // 
            this.btnTrayUpPos1.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos1.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayUpPos1.BorderRadius = 10;
            this.btnTrayUpPos1.BorderSize = 0;
            this.btnTrayUpPos1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUpPos1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUpPos1.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos1.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUpPos1.FlatAppearance.BorderSize = 0;
            this.btnTrayUpPos1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUpPos1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUpPos1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUpPos1.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUpPos1.Location = new System.Drawing.Point(300, 65);
            this.btnTrayUpPos1.Name = "btnTrayUpPos1";
            this.btnTrayUpPos1.Size = new System.Drawing.Size(79, 26);
            this.btnTrayUpPos1.TabIndex = 6;
            this.btnTrayUpPos1.Text = "Set";
            this.btnTrayUpPos1.TextColor = System.Drawing.Color.Black;
            this.btnTrayUpPos1.UseVisualStyleBackColor = false;
            this.btnTrayUpPos1.Click += new System.EventHandler(this.Control_Click);
            // 
            // txtCylSpdProd
            // 
            this.txtCylSpdProd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCylSpdProd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCylSpdProd.ForeColor = System.Drawing.Color.DimGray;
            this.txtCylSpdProd.Location = new System.Drawing.Point(236, 225);
            this.txtCylSpdProd.Name = "txtCylSpdProd";
            this.txtCylSpdProd.Size = new System.Drawing.Size(58, 23);
            this.txtCylSpdProd.TabIndex = 5;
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
            this.bcLabel7.Location = new System.Drawing.Point(3, 257);
            this.bcLabel7.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel7.Name = "bcLabel7";
            this.bcLabel7.Size = new System.Drawing.Size(227, 26);
            this.bcLabel7.TabIndex = 3;
            this.bcLabel7.Text = "Move Speed(0~43mm/sec)";
            this.bcLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel7.TextColor = System.Drawing.Color.Black;
            // 
            // txtTrayDownPos
            // 
            this.txtTrayDownPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayDownPos.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayDownPos.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayDownPos.Location = new System.Drawing.Point(236, 33);
            this.txtTrayDownPos.Name = "txtTrayDownPos";
            this.txtTrayDownPos.Size = new System.Drawing.Size(58, 23);
            this.txtTrayDownPos.TabIndex = 5;
            // 
            // btnTrayDownPos
            // 
            this.btnTrayDownPos.BackColor = System.Drawing.Color.Silver;
            this.btnTrayDownPos.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayDownPos.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayDownPos.BorderRadius = 10;
            this.btnTrayDownPos.BorderSize = 0;
            this.btnTrayDownPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayDownPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayDownPos.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayDownPos.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayDownPos.FlatAppearance.BorderSize = 0;
            this.btnTrayDownPos.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayDownPos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayDownPos.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayDownPos.ForeColor = System.Drawing.Color.Black;
            this.btnTrayDownPos.Location = new System.Drawing.Point(300, 33);
            this.btnTrayDownPos.Name = "btnTrayDownPos";
            this.btnTrayDownPos.Size = new System.Drawing.Size(79, 26);
            this.btnTrayDownPos.TabIndex = 6;
            this.btnTrayDownPos.Text = "Set";
            this.btnTrayDownPos.TextColor = System.Drawing.Color.Black;
            this.btnTrayDownPos.UseVisualStyleBackColor = false;
            this.btnTrayDownPos.Click += new System.EventHandler(this.Control_Click);
            // 
            // txtTrayUpPos1
            // 
            this.txtTrayUpPos1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpPos1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpPos1.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpPos1.Location = new System.Drawing.Point(236, 65);
            this.txtTrayUpPos1.Name = "txtTrayUpPos1";
            this.txtTrayUpPos1.Size = new System.Drawing.Size(58, 23);
            this.txtTrayUpPos1.TabIndex = 5;
            // 
            // bcLabel1
            // 
            this.bcLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel1.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel1.BorderRadius = 5;
            this.bcLabel1.BorderSize = 0;
            this.bcLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel1.ForeColor = System.Drawing.Color.Black;
            this.bcLabel1.Location = new System.Drawing.Point(3, 97);
            this.bcLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel1.Name = "bcLabel1";
            this.bcLabel1.Size = new System.Drawing.Size(227, 26);
            this.bcLabel1.TabIndex = 3;
            this.bcLabel1.Text = "Tray Up Position2(mm)";
            this.bcLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel1.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel2
            // 
            this.bcLabel2.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel2.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel2.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel2.BorderRadius = 5;
            this.bcLabel2.BorderSize = 0;
            this.bcLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel2.ForeColor = System.Drawing.Color.Black;
            this.bcLabel2.Location = new System.Drawing.Point(3, 129);
            this.bcLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel2.Name = "bcLabel2";
            this.bcLabel2.Size = new System.Drawing.Size(227, 26);
            this.bcLabel2.TabIndex = 3;
            this.bcLabel2.Text = "Tray Up Position3(mm)";
            this.bcLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel2.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel16
            // 
            this.bcLabel16.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel16.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel16.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel16.BorderRadius = 5;
            this.bcLabel16.BorderSize = 0;
            this.bcLabel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel16.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel16.ForeColor = System.Drawing.Color.Black;
            this.bcLabel16.Location = new System.Drawing.Point(3, 161);
            this.bcLabel16.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel16.Name = "bcLabel16";
            this.bcLabel16.Size = new System.Drawing.Size(227, 26);
            this.bcLabel16.TabIndex = 3;
            this.bcLabel16.Text = "Tray Up Position4(mm)";
            this.bcLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel16.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel17
            // 
            this.bcLabel17.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel17.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel17.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel17.BorderRadius = 5;
            this.bcLabel17.BorderSize = 0;
            this.bcLabel17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel17.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel17.ForeColor = System.Drawing.Color.Black;
            this.bcLabel17.Location = new System.Drawing.Point(3, 193);
            this.bcLabel17.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel17.Name = "bcLabel17";
            this.bcLabel17.Size = new System.Drawing.Size(227, 26);
            this.bcLabel17.TabIndex = 3;
            this.bcLabel17.Text = "Tray Up Position5(mm)";
            this.bcLabel17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel17.TextColor = System.Drawing.Color.Black;
            // 
            // txtTrayUpPos2
            // 
            this.txtTrayUpPos2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpPos2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpPos2.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpPos2.Location = new System.Drawing.Point(236, 97);
            this.txtTrayUpPos2.Name = "txtTrayUpPos2";
            this.txtTrayUpPos2.Size = new System.Drawing.Size(58, 23);
            this.txtTrayUpPos2.TabIndex = 5;
            // 
            // txtTrayUpPos3
            // 
            this.txtTrayUpPos3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpPos3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpPos3.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpPos3.Location = new System.Drawing.Point(236, 129);
            this.txtTrayUpPos3.Name = "txtTrayUpPos3";
            this.txtTrayUpPos3.Size = new System.Drawing.Size(58, 23);
            this.txtTrayUpPos3.TabIndex = 5;
            // 
            // txtTrayUpPos4
            // 
            this.txtTrayUpPos4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpPos4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpPos4.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpPos4.Location = new System.Drawing.Point(236, 161);
            this.txtTrayUpPos4.Name = "txtTrayUpPos4";
            this.txtTrayUpPos4.Size = new System.Drawing.Size(58, 23);
            this.txtTrayUpPos4.TabIndex = 5;
            // 
            // txtTrayUpPos5
            // 
            this.txtTrayUpPos5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpPos5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpPos5.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpPos5.Location = new System.Drawing.Point(236, 193);
            this.txtTrayUpPos5.Name = "txtTrayUpPos5";
            this.txtTrayUpPos5.Size = new System.Drawing.Size(58, 23);
            this.txtTrayUpPos5.TabIndex = 5;
            // 
            // btnTrayUpPos2
            // 
            this.btnTrayUpPos2.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos2.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos2.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayUpPos2.BorderRadius = 10;
            this.btnTrayUpPos2.BorderSize = 0;
            this.btnTrayUpPos2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUpPos2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUpPos2.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos2.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUpPos2.FlatAppearance.BorderSize = 0;
            this.btnTrayUpPos2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUpPos2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUpPos2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUpPos2.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUpPos2.Location = new System.Drawing.Point(300, 97);
            this.btnTrayUpPos2.Name = "btnTrayUpPos2";
            this.btnTrayUpPos2.Size = new System.Drawing.Size(79, 26);
            this.btnTrayUpPos2.TabIndex = 6;
            this.btnTrayUpPos2.Text = "Set";
            this.btnTrayUpPos2.TextColor = System.Drawing.Color.Black;
            this.btnTrayUpPos2.UseVisualStyleBackColor = false;
            this.btnTrayUpPos2.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnTrayUpPos3
            // 
            this.btnTrayUpPos3.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos3.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos3.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayUpPos3.BorderRadius = 10;
            this.btnTrayUpPos3.BorderSize = 0;
            this.btnTrayUpPos3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUpPos3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUpPos3.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos3.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUpPos3.FlatAppearance.BorderSize = 0;
            this.btnTrayUpPos3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUpPos3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUpPos3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUpPos3.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUpPos3.Location = new System.Drawing.Point(300, 129);
            this.btnTrayUpPos3.Name = "btnTrayUpPos3";
            this.btnTrayUpPos3.Size = new System.Drawing.Size(79, 26);
            this.btnTrayUpPos3.TabIndex = 6;
            this.btnTrayUpPos3.Text = "Set";
            this.btnTrayUpPos3.TextColor = System.Drawing.Color.Black;
            this.btnTrayUpPos3.UseVisualStyleBackColor = false;
            this.btnTrayUpPos3.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnTrayUpPos4
            // 
            this.btnTrayUpPos4.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos4.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos4.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayUpPos4.BorderRadius = 10;
            this.btnTrayUpPos4.BorderSize = 0;
            this.btnTrayUpPos4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUpPos4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUpPos4.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos4.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUpPos4.FlatAppearance.BorderSize = 0;
            this.btnTrayUpPos4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUpPos4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUpPos4.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUpPos4.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUpPos4.Location = new System.Drawing.Point(300, 161);
            this.btnTrayUpPos4.Name = "btnTrayUpPos4";
            this.btnTrayUpPos4.Size = new System.Drawing.Size(79, 26);
            this.btnTrayUpPos4.TabIndex = 6;
            this.btnTrayUpPos4.Text = "Set";
            this.btnTrayUpPos4.TextColor = System.Drawing.Color.Black;
            this.btnTrayUpPos4.UseVisualStyleBackColor = false;
            this.btnTrayUpPos4.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnTrayUpPos5
            // 
            this.btnTrayUpPos5.BackColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos5.BackgroundColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos5.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrayUpPos5.BorderRadius = 10;
            this.btnTrayUpPos5.BorderSize = 0;
            this.btnTrayUpPos5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrayUpPos5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTrayUpPos5.FbOffColor = System.Drawing.Color.Silver;
            this.btnTrayUpPos5.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnTrayUpPos5.FlatAppearance.BorderSize = 0;
            this.btnTrayUpPos5.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnTrayUpPos5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrayUpPos5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrayUpPos5.ForeColor = System.Drawing.Color.Black;
            this.btnTrayUpPos5.Location = new System.Drawing.Point(300, 193);
            this.btnTrayUpPos5.Name = "btnTrayUpPos5";
            this.btnTrayUpPos5.Size = new System.Drawing.Size(79, 26);
            this.btnTrayUpPos5.TabIndex = 6;
            this.btnTrayUpPos5.Text = "Set";
            this.btnTrayUpPos5.TextColor = System.Drawing.Color.Black;
            this.btnTrayUpPos5.UseVisualStyleBackColor = false;
            this.btnTrayUpPos5.Click += new System.EventHandler(this.Control_Click);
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
            this.bcLabel18.Location = new System.Drawing.Point(3, 289);
            this.bcLabel18.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel18.Name = "bcLabel18";
            this.bcLabel18.Size = new System.Drawing.Size(227, 28);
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
            this.txtVelocity.Location = new System.Drawing.Point(236, 289);
            this.txtVelocity.Name = "txtVelocity";
            this.txtVelocity.Size = new System.Drawing.Size(58, 23);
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
            this.btnVelocity.Location = new System.Drawing.Point(300, 289);
            this.btnVelocity.Name = "btnVelocity";
            this.btnVelocity.Size = new System.Drawing.Size(79, 28);
            this.btnVelocity.TabIndex = 6;
            this.btnVelocity.Text = "Set";
            this.btnVelocity.TextColor = System.Drawing.Color.Black;
            this.btnVelocity.UseVisualStyleBackColor = false;
            this.btnVelocity.Click += new System.EventHandler(this.Control_Click);
            // 
            // tableLayoutPanel11
            // 
            this.tableLayoutPanel11.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel11.ColumnCount = 3;
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tableLayoutPanel11.Controls.Add(this.label7, 0, 0);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel12, 0, 1);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel11, 0, 2);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel10, 0, 3);
            this.tableLayoutPanel11.Controls.Add(this.btnDownHoldTime, 2, 3);
            this.tableLayoutPanel11.Controls.Add(this.btnUpHoldTime, 2, 2);
            this.tableLayoutPanel11.Controls.Add(this.txtSeqDelay, 1, 1);
            this.tableLayoutPanel11.Controls.Add(this.txtTrayUpTimeOut, 1, 2);
            this.tableLayoutPanel11.Controls.Add(this.txtTrayDownTimeOut, 1, 3);
            this.tableLayoutPanel11.Controls.Add(this.btnSeqDelay, 2, 1);
            this.tableLayoutPanel11.Controls.Add(this.bcLabel5, 0, 4);
            this.tableLayoutPanel11.Controls.Add(this.btnResetCleanCnt, 2, 4);
            this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel11.Location = new System.Drawing.Point(0, 1520);
            this.tableLayoutPanel11.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel11.Name = "tableLayoutPanel11";
            this.tableLayoutPanel11.RowCount = 5;
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel11.Size = new System.Drawing.Size(382, 170);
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
            this.label7.Size = new System.Drawing.Size(376, 28);
            this.label7.TabIndex = 18;
            this.label7.Text = "Tray Setting";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bcLabel12
            // 
            this.bcLabel12.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel12.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel12.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel12.BorderRadius = 5;
            this.bcLabel12.BorderSize = 0;
            this.bcLabel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel12.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel12.ForeColor = System.Drawing.Color.Black;
            this.bcLabel12.Location = new System.Drawing.Point(3, 37);
            this.bcLabel12.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel12.Name = "bcLabel12";
            this.bcLabel12.Size = new System.Drawing.Size(227, 28);
            this.bcLabel12.TabIndex = 3;
            this.bcLabel12.Text = "Sequence Delay(sec)";
            this.bcLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel12.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel11
            // 
            this.bcLabel11.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel11.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel11.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel11.BorderRadius = 5;
            this.bcLabel11.BorderSize = 0;
            this.bcLabel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel11.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel11.ForeColor = System.Drawing.Color.Black;
            this.bcLabel11.Location = new System.Drawing.Point(3, 71);
            this.bcLabel11.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel11.Name = "bcLabel11";
            this.bcLabel11.Size = new System.Drawing.Size(227, 28);
            this.bcLabel11.TabIndex = 3;
            this.bcLabel11.Text = "Up Timeout(sec)";
            this.bcLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel11.TextColor = System.Drawing.Color.Black;
            // 
            // bcLabel10
            // 
            this.bcLabel10.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel10.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel10.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel10.BorderRadius = 5;
            this.bcLabel10.BorderSize = 0;
            this.bcLabel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel10.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel10.ForeColor = System.Drawing.Color.Black;
            this.bcLabel10.Location = new System.Drawing.Point(3, 105);
            this.bcLabel10.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel10.Name = "bcLabel10";
            this.bcLabel10.Size = new System.Drawing.Size(227, 28);
            this.bcLabel10.TabIndex = 3;
            this.bcLabel10.Text = "Down Timeout(sec)";
            this.bcLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcLabel10.TextColor = System.Drawing.Color.Black;
            // 
            // btnDownHoldTime
            // 
            this.btnDownHoldTime.BackColor = System.Drawing.Color.Silver;
            this.btnDownHoldTime.BackgroundColor = System.Drawing.Color.Silver;
            this.btnDownHoldTime.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnDownHoldTime.BorderRadius = 10;
            this.btnDownHoldTime.BorderSize = 0;
            this.btnDownHoldTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownHoldTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDownHoldTime.FbOffColor = System.Drawing.Color.Silver;
            this.btnDownHoldTime.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnDownHoldTime.FlatAppearance.BorderSize = 0;
            this.btnDownHoldTime.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnDownHoldTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownHoldTime.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownHoldTime.ForeColor = System.Drawing.Color.Black;
            this.btnDownHoldTime.Location = new System.Drawing.Point(300, 105);
            this.btnDownHoldTime.Name = "btnDownHoldTime";
            this.btnDownHoldTime.Size = new System.Drawing.Size(79, 28);
            this.btnDownHoldTime.TabIndex = 6;
            this.btnDownHoldTime.Text = "Set";
            this.btnDownHoldTime.TextColor = System.Drawing.Color.Black;
            this.btnDownHoldTime.UseVisualStyleBackColor = false;
            this.btnDownHoldTime.Click += new System.EventHandler(this.Control_Click);
            // 
            // btnUpHoldTime
            // 
            this.btnUpHoldTime.BackColor = System.Drawing.Color.Silver;
            this.btnUpHoldTime.BackgroundColor = System.Drawing.Color.Silver;
            this.btnUpHoldTime.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnUpHoldTime.BorderRadius = 10;
            this.btnUpHoldTime.BorderSize = 0;
            this.btnUpHoldTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpHoldTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpHoldTime.FbOffColor = System.Drawing.Color.Silver;
            this.btnUpHoldTime.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnUpHoldTime.FlatAppearance.BorderSize = 0;
            this.btnUpHoldTime.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnUpHoldTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpHoldTime.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpHoldTime.ForeColor = System.Drawing.Color.Black;
            this.btnUpHoldTime.Location = new System.Drawing.Point(300, 71);
            this.btnUpHoldTime.Name = "btnUpHoldTime";
            this.btnUpHoldTime.Size = new System.Drawing.Size(79, 28);
            this.btnUpHoldTime.TabIndex = 6;
            this.btnUpHoldTime.Text = "Set";
            this.btnUpHoldTime.TextColor = System.Drawing.Color.Black;
            this.btnUpHoldTime.UseVisualStyleBackColor = false;
            this.btnUpHoldTime.Click += new System.EventHandler(this.Control_Click);
            // 
            // txtSeqDelay
            // 
            this.txtSeqDelay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSeqDelay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSeqDelay.ForeColor = System.Drawing.Color.DimGray;
            this.txtSeqDelay.Location = new System.Drawing.Point(236, 37);
            this.txtSeqDelay.Name = "txtSeqDelay";
            this.txtSeqDelay.Size = new System.Drawing.Size(58, 23);
            this.txtSeqDelay.TabIndex = 5;
            // 
            // txtTrayUpTimeOut
            // 
            this.txtTrayUpTimeOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayUpTimeOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayUpTimeOut.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayUpTimeOut.Location = new System.Drawing.Point(236, 71);
            this.txtTrayUpTimeOut.Name = "txtTrayUpTimeOut";
            this.txtTrayUpTimeOut.Size = new System.Drawing.Size(58, 23);
            this.txtTrayUpTimeOut.TabIndex = 5;
            // 
            // txtTrayDownTimeOut
            // 
            this.txtTrayDownTimeOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrayDownTimeOut.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrayDownTimeOut.ForeColor = System.Drawing.Color.DimGray;
            this.txtTrayDownTimeOut.Location = new System.Drawing.Point(236, 105);
            this.txtTrayDownTimeOut.Name = "txtTrayDownTimeOut";
            this.txtTrayDownTimeOut.Size = new System.Drawing.Size(58, 23);
            this.txtTrayDownTimeOut.TabIndex = 5;
            // 
            // btnSeqDelay
            // 
            this.btnSeqDelay.BackColor = System.Drawing.Color.Silver;
            this.btnSeqDelay.BackgroundColor = System.Drawing.Color.Silver;
            this.btnSeqDelay.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSeqDelay.BorderRadius = 10;
            this.btnSeqDelay.BorderSize = 0;
            this.btnSeqDelay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSeqDelay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSeqDelay.FbOffColor = System.Drawing.Color.Silver;
            this.btnSeqDelay.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnSeqDelay.FlatAppearance.BorderSize = 0;
            this.btnSeqDelay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSeaGreen;
            this.btnSeqDelay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeqDelay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeqDelay.ForeColor = System.Drawing.Color.Black;
            this.btnSeqDelay.Location = new System.Drawing.Point(300, 37);
            this.btnSeqDelay.Name = "btnSeqDelay";
            this.btnSeqDelay.Size = new System.Drawing.Size(79, 28);
            this.btnSeqDelay.TabIndex = 6;
            this.btnSeqDelay.Text = "Set";
            this.btnSeqDelay.TextColor = System.Drawing.Color.Black;
            this.btnSeqDelay.UseVisualStyleBackColor = false;
            this.btnSeqDelay.Click += new System.EventHandler(this.Control_Click);
            // 
            // bcLabel5
            // 
            this.bcLabel5.BackColor = System.Drawing.Color.Transparent;
            this.bcLabel5.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcLabel5.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcLabel5.BorderRadius = 5;
            this.bcLabel5.BorderSize = 0;
            this.bcLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcLabel5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcLabel5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcLabel5.ForeColor = System.Drawing.Color.Black;
            this.bcLabel5.Location = new System.Drawing.Point(3, 139);
            this.bcLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.bcLabel5.Name = "bcLabel5";
            this.bcLabel5.Size = new System.Drawing.Size(227, 28);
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
            this.btnResetCleanCnt.Location = new System.Drawing.Point(300, 139);
            this.btnResetCleanCnt.Name = "btnResetCleanCnt";
            this.btnResetCleanCnt.Size = new System.Drawing.Size(79, 28);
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
            this.cbSelectIO.SelectedIndexChanged += new System.EventHandler(this.cbSelectIO_SelectedIndexChanged);
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 1;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel12, 2);
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel12.Controls.Add(this.elementHost1, 0, 1);
            this.tableLayoutPanel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel12.Location = new System.Drawing.Point(346, 3);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 2;
            this.tableLayoutPanel2.SetRowSpan(this.tableLayoutPanel12, 2);
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34.55497F));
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
            // elementHost1
            // 
            this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHost1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.elementHost1.Location = new System.Drawing.Point(3, 33);
            this.elementHost1.Name = "elementHost1";
            this.elementHost1.Size = new System.Drawing.Size(520, 458);
            this.elementHost1.TabIndex = 20;
            this.elementHost1.Text = "elementHost1";
            this.elementHost1.Child = null;
            // 
            // timerRenew
            // 
            this.timerRenew.Interval = 500;
            this.timerRenew.Tick += new System.EventHandler(this.timerRenew_Tick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Silver;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridViewTextBoxColumn1.HeaderText = "No.";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 30;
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
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridViewTextBoxColumn3.HeaderText = "Category";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn4.HeaderText = "Category";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridViewTextBoxColumn5.HeaderText = "Value";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dataGridViewTextBoxColumn6.HeaderText = "No.";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn7.HeaderText = "Descriptioin";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
            this.dataGridViewImageColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn8.HeaderText = "Category - Tray";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn9.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridViewTextBoxColumn9.HeaderText = "Value";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn10.HeaderText = "No.";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridViewTextBoxColumn11.HeaderText = "Descriptioin";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewImageColumn2
            // 
            this.dataGridViewImageColumn2.HeaderText = "Status";
            this.dataGridViewImageColumn2.MinimumWidth = 8;
            this.dataGridViewImageColumn2.Name = "dataGridViewImageColumn2";
            this.dataGridViewImageColumn2.ReadOnly = true;
            this.dataGridViewImageColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewImageColumn2.Width = 150;
            // 
            // MaintenanceControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.tableLayoutPanel2);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "MaintenanceControl";
            this.Size = new System.Drawing.Size(1280, 500);
            this.Load += new System.EventHandler(this.MaintenanceControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIoList)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tlpControl.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacOffset)).EndInit();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel10.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tableLayoutPanel11.ResumeLayout(false);
            this.tableLayoutPanel11.PerformLayout();
            this.tlpSensorStatus.ResumeLayout(false);
            this.tlpSensorStatus.PerformLayout();
            this.tableLayoutPanel12.ResumeLayout(false);
            this.tableLayoutPanel12.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvIoList;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn1;
        private System.Windows.Forms.DataGridViewImageColumn dataGridViewImageColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.TableLayoutPanel tlpControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        public BCCustomControls.BCControls.BCToggleButton togDriveEnable;
        private BCCustomControls.BCControls.BCButton btnModeSet;
        private BCCustomControls.BCControls.BCRadioButton radManual;
        private BCCustomControls.BCControls.BCRadioButton radProduct;
        private BCCustomControls.BCControls.BCRadioButton radMaint;
        public BCCustomControls.BCControls.BCButton btnAlarmReset;
        private System.Windows.Forms.ImageList imgPlcControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label labelProductionMode;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label labelTrayControl;
        public BCCustomControls.BCControls.BCToggleButton togSideAlign;
        public BCCustomControls.BCControls.BCToggleButton togFrontAlign;
        public BCCustomControls.BCControls.BCToggleButton togCalCylinder;
        public BCCustomControls.BCControls.BCButton btnEquipmentInit;
        public BCCustomControls.BCControls.BCToggleButton togHvPower;
        public BCCustomControls.BCControls.BCToggleButton togCalPower;
        public BCCustomControls.BCControls.BCButton btnTrayUp;
        public BCCustomControls.BCControls.BCButton btnJogHome;
        public BCCustomControls.BCControls.BCButton btnTrayDown;
        public BCCustomControls.BCControls.BCToggleButton togJogEnable;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label label1;
        public BCCustomControls.BCControls.BCToggleButton togMainVacuum;
        public BCCustomControls.BCControls.BCToggleButton togVacuumLane1;
        public BCCustomControls.BCControls.BCToggleButton togVacuumLane2;
        public BCCustomControls.BCControls.BCToggleButton togVacuumLane3;
        private BCCustomControls.BCControls.BCLabel bcLabel14;
        public BCCustomControls.BCControls.BCButton btnServoValueP;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private System.Windows.Forms.Label label2;
        private BCCustomControls.BCControls.BCLabel bcLabel13;
        public BCCustomControls.BCControls.BCButton btnServoValueV;
        private System.Windows.Forms.Label labelMainControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label4;
        public BCCustomControls.BCControls.BCToggleButton togVentLane1;
        public BCCustomControls.BCControls.BCToggleButton togVentLane2;
        public BCCustomControls.BCControls.BCToggleButton togVentLane3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        public BCCustomControls.BCControls.BCToggleButton togDoorCenter1;
        public BCCustomControls.BCControls.BCToggleButton togDoorCenter2;
        public BCCustomControls.BCControls.BCToggleButton togShutter;
        public BCCustomControls.BCControls.BCToggleButton togDoorInlet;
        public BCCustomControls.BCControls.BCToggleButton togDoorOutlet;
        public BCCustomControls.BCControls.BCToggleButton togDamper;
        private System.Windows.Forms.TableLayoutPanel tlpSensorStatus;
        private System.Windows.Forms.Label labelSensorStatus;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel11;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.DataGridView dgvVacOffset;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVacuumRange;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVacSvr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVacSmc1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVacSmc2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVacSmc3;
        public BCCustomControls.BCControls.BCButton btnVacOffsetRead;
        public BCCustomControls.BCControls.BCButton btnVacOffsetWrite;
        private BCCustomControls.BCControls.BCLabel bcLabel3;
        private BCCustomControls.BCControls.BCLabel bcLabel4;
        private BCCustomControls.BCControls.BCLabel bcLabel6;
        private BCCustomControls.BCControls.BCLabel bcLabel7;
        public BCCustomControls.BCControls.BCButton btnTrayDownPos;
        public BCCustomControls.BCControls.BCButton btnTrayUpPos1;
        public BCCustomControls.BCControls.BCButton btnCylSpdProd;
        public BCCustomControls.BCControls.BCButton btnCylSpdMan;
        public BCCustomControls.BCControls.BCButton btnForceStop;
        private BCCustomControls.BCControls.BCLabel bcLabel12;
        private BCCustomControls.BCControls.BCLabel bcLabel11;
        private BCCustomControls.BCControls.BCLabel bcLabel10;
        private BCCustomControls.BCControls.BCLabel bcLabel5;
        public BCCustomControls.BCControls.BCButton btnSeqDelay;
        public BCCustomControls.BCControls.BCButton btnUpHoldTime;
        public BCCustomControls.BCControls.BCButton btnDownHoldTime;
        public BCCustomControls.BCControls.BCButton btnResetCleanCnt;
        private System.Windows.Forms.Timer timerRenew;
        private System.Windows.Forms.Label labelSelectIO;
        private System.Windows.Forms.ComboBox cbSelectIO;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.Integration.ElementHost elementHost1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewImageColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private BCCustomControls.BCControls.BCLabel bcLabel1;
        private BCCustomControls.BCControls.BCLabel bcLabel2;
        private BCCustomControls.BCControls.BCLabel bcLabel16;
        private BCCustomControls.BCControls.BCLabel bcLabel17;
        public BCCustomControls.BCControls.BCButton btnTrayUpPos2;
        public BCCustomControls.BCControls.BCButton btnTrayUpPos3;
        public BCCustomControls.BCControls.BCButton btnTrayUpPos4;
        public BCCustomControls.BCControls.BCButton btnTrayUpPos5;
        private System.Windows.Forms.TextBox txtServoValueP;
        private System.Windows.Forms.TextBox txtServoValueV;
        private System.Windows.Forms.TextBox txtTrayUpPos1;
        private System.Windows.Forms.TextBox txtCylSpdProd;
        private System.Windows.Forms.TextBox txtCylSpdMan;
        private System.Windows.Forms.TextBox txtSeqDelay;
        private System.Windows.Forms.TextBox txtTrayUpTimeOut;
        private System.Windows.Forms.TextBox txtTrayDownTimeOut;
        private System.Windows.Forms.TextBox txtTrayUpPos2;
        private System.Windows.Forms.TextBox txtTrayUpPos3;
        private System.Windows.Forms.TextBox txtTrayUpPos4;
        private System.Windows.Forms.TextBox txtTrayUpPos5;
        private System.Windows.Forms.TextBox txtTrayDownPos;
        private BCCustomControls.BCControls.BCLabel bcLabel18;
        private System.Windows.Forms.TextBox txtVelocity;
        public BCCustomControls.BCControls.BCButton btnVelocity;
        public BCCustomControls.BCControls.BCButton btnRepeatIO;
        private System.Windows.Forms.CheckBox cbInterlockBypass;
    }
}
