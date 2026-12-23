
namespace Monitor.UserControls.StageStatus
{
    partial class ChamberStatusControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.lblOpMode = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbOperationStatus = new System.Windows.Forms.Label();
            this.lbOperationMode = new System.Windows.Forms.Label();
            this.lbOperationMode2 = new System.Windows.Forms.Label();
            this.labelStatus1 = new System.Windows.Forms.Label();
            this.lblStep = new System.Windows.Forms.Label();
            this.labelStatus3 = new System.Windows.Forms.Label();
            this.labelStatus4 = new System.Windows.Forms.Label();
            this.lblTrayId = new System.Windows.Forms.Label();
            this.labelVal7 = new System.Windows.Forms.Label();
            this.labelStatus5 = new System.Windows.Forms.Label();
            this.lblDoorState = new System.Windows.Forms.Label();
            this.labelStatus7 = new System.Windows.Forms.Label();
            this.labelStatus2 = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.labelVal3 = new System.Windows.Forms.Label();
            this.dgvStepInfo = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelStatus6 = new System.Windows.Forms.Label();
            this.labelVal6 = new System.Windows.Forms.Label();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStepInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel5.ColumnCount = 14;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333402F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.332569F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 145F));
            this.tableLayoutPanel5.Controls.Add(this.lblOpMode, 6, 1);
            this.tableLayoutPanel5.Controls.Add(this.label1, 6, 0);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationStatus, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationMode, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.lbOperationMode2, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus1, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblStep, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus3, 2, 2);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus4, 10, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblTrayId, 10, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelVal7, 8, 2);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus5, 8, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblDoorState, 8, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus7, 6, 2);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus2, 4, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblState, 4, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelVal3, 4, 2);
            this.tableLayoutPanel5.Controls.Add(this.dgvStepInfo, 12, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelStatus6, 13, 1);
            this.tableLayoutPanel5.Controls.Add(this.labelVal6, 13, 2);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 4;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(1173, 116);
            this.tableLayoutPanel5.TabIndex = 1;
            // 
            // lblOpMode
            // 
            this.lblOpMode.AutoEllipsis = true;
            this.lblOpMode.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lblOpMode, 2);
            this.lblOpMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOpMode.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpMode.Location = new System.Drawing.Point(441, 26);
            this.lblOpMode.Margin = new System.Windows.Forms.Padding(3);
            this.lblOpMode.Name = "lblOpMode";
            this.lblOpMode.Size = new System.Drawing.Size(140, 17);
            this.lblOpMode.TabIndex = 53;
            this.lblOpMode.Text = "-";
            this.lblOpMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.label1, 2);
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(441, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 17);
            this.label1.TabIndex = 52;
            this.label1.Text = "OpMode";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbOperationStatus
            // 
            this.lbOperationStatus.AutoEllipsis = true;
            this.lbOperationStatus.AutoSize = true;
            this.lbOperationStatus.BackColor = System.Drawing.Color.Gray;
            this.tableLayoutPanel5.SetColumnSpan(this.lbOperationStatus, 2);
            this.lbOperationStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationStatus.Location = new System.Drawing.Point(3, 49);
            this.lbOperationStatus.Margin = new System.Windows.Forms.Padding(3);
            this.lbOperationStatus.Name = "lbOperationStatus";
            this.lbOperationStatus.Size = new System.Drawing.Size(140, 17);
            this.lbOperationStatus.TabIndex = 26;
            this.lbOperationStatus.Text = "DISCONNECT";
            this.lbOperationStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbOperationMode
            // 
            this.lbOperationMode.AutoEllipsis = true;
            this.lbOperationMode.AutoSize = true;
            this.lbOperationMode.BackColor = System.Drawing.Color.Gray;
            this.tableLayoutPanel5.SetColumnSpan(this.lbOperationMode, 2);
            this.lbOperationMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationMode.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationMode.Location = new System.Drawing.Point(3, 26);
            this.lbOperationMode.Margin = new System.Windows.Forms.Padding(3);
            this.lbOperationMode.Name = "lbOperationMode";
            this.lbOperationMode.Size = new System.Drawing.Size(140, 17);
            this.lbOperationMode.TabIndex = 24;
            this.lbOperationMode.Text = "NONE";
            this.lbOperationMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbOperationMode2
            // 
            this.lbOperationMode2.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lbOperationMode2, 2);
            this.lbOperationMode2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOperationMode2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOperationMode2.Location = new System.Drawing.Point(3, 3);
            this.lbOperationMode2.Margin = new System.Windows.Forms.Padding(3);
            this.lbOperationMode2.Name = "lbOperationMode2";
            this.lbOperationMode2.Size = new System.Drawing.Size(140, 17);
            this.lbOperationMode2.TabIndex = 23;
            this.lbOperationMode2.Text = "Mode / Status";
            this.lbOperationMode2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus1
            // 
            this.labelStatus1.BackColor = System.Drawing.Color.White;
            this.labelStatus1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.labelStatus1, 2);
            this.labelStatus1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus1.Location = new System.Drawing.Point(149, 3);
            this.labelStatus1.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus1.Name = "labelStatus1";
            this.labelStatus1.Size = new System.Drawing.Size(140, 17);
            this.labelStatus1.TabIndex = 27;
            this.labelStatus1.Text = "Step";
            this.labelStatus1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStep
            // 
            this.lblStep.AutoEllipsis = true;
            this.lblStep.AutoSize = true;
            this.lblStep.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lblStep, 2);
            this.lblStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStep.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStep.Location = new System.Drawing.Point(149, 26);
            this.lblStep.Margin = new System.Windows.Forms.Padding(3);
            this.lblStep.Name = "lblStep";
            this.lblStep.Size = new System.Drawing.Size(140, 17);
            this.lblStep.TabIndex = 28;
            this.lblStep.Text = "-";
            this.lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus3
            // 
            this.labelStatus3.BackColor = System.Drawing.Color.White;
            this.labelStatus3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel5.SetColumnSpan(this.labelStatus3, 2);
            this.labelStatus3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus3.Location = new System.Drawing.Point(149, 49);
            this.labelStatus3.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus3.Name = "labelStatus3";
            this.labelStatus3.Size = new System.Drawing.Size(140, 17);
            this.labelStatus3.TabIndex = 27;
            this.labelStatus3.Text = "Start Time";
            this.labelStatus3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus4
            // 
            this.labelStatus4.BackColor = System.Drawing.Color.White;
            this.labelStatus4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.labelStatus4, 2);
            this.labelStatus4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus4.Location = new System.Drawing.Point(733, 3);
            this.labelStatus4.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus4.Name = "labelStatus4";
            this.labelStatus4.Size = new System.Drawing.Size(140, 17);
            this.labelStatus4.TabIndex = 27;
            this.labelStatus4.Text = "Tray ID";
            this.labelStatus4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTrayId
            // 
            this.lblTrayId.AutoEllipsis = true;
            this.lblTrayId.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lblTrayId, 2);
            this.lblTrayId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrayId.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrayId.Location = new System.Drawing.Point(733, 26);
            this.lblTrayId.Margin = new System.Windows.Forms.Padding(3);
            this.lblTrayId.Name = "lblTrayId";
            this.lblTrayId.Size = new System.Drawing.Size(140, 17);
            this.lblTrayId.TabIndex = 28;
            this.lblTrayId.Text = "-";
            this.lblTrayId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelVal7
            // 
            this.labelVal7.AutoEllipsis = true;
            this.labelVal7.AutoSize = true;
            this.labelVal7.BackColor = System.Drawing.Color.White;
            this.labelVal7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel5.SetColumnSpan(this.labelVal7, 2);
            this.labelVal7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelVal7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVal7.Location = new System.Drawing.Point(587, 49);
            this.labelVal7.Margin = new System.Windows.Forms.Padding(3);
            this.labelVal7.Name = "labelVal7";
            this.labelVal7.Size = new System.Drawing.Size(140, 17);
            this.labelVal7.TabIndex = 28;
            this.labelVal7.Text = "-";
            this.labelVal7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus5
            // 
            this.labelStatus5.BackColor = System.Drawing.Color.White;
            this.labelStatus5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.labelStatus5, 2);
            this.labelStatus5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus5.Location = new System.Drawing.Point(587, 3);
            this.labelStatus5.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus5.Name = "labelStatus5";
            this.labelStatus5.Size = new System.Drawing.Size(140, 17);
            this.labelStatus5.TabIndex = 27;
            this.labelStatus5.Text = "Door";
            this.labelStatus5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDoorState
            // 
            this.lblDoorState.AutoEllipsis = true;
            this.lblDoorState.AutoSize = true;
            this.lblDoorState.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lblDoorState, 2);
            this.lblDoorState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDoorState.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoorState.Location = new System.Drawing.Point(587, 26);
            this.lblDoorState.Margin = new System.Windows.Forms.Padding(3);
            this.lblDoorState.Name = "lblDoorState";
            this.lblDoorState.Size = new System.Drawing.Size(140, 17);
            this.lblDoorState.TabIndex = 28;
            this.lblDoorState.Text = "Close";
            this.lblDoorState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus7
            // 
            this.labelStatus7.BackColor = System.Drawing.Color.White;
            this.labelStatus7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel5.SetColumnSpan(this.labelStatus7, 2);
            this.labelStatus7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus7.Location = new System.Drawing.Point(441, 49);
            this.labelStatus7.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus7.Name = "labelStatus7";
            this.labelStatus7.Size = new System.Drawing.Size(140, 17);
            this.labelStatus7.TabIndex = 27;
            this.labelStatus7.Text = "Elapsed Time";
            this.labelStatus7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStatus2
            // 
            this.labelStatus2.BackColor = System.Drawing.Color.White;
            this.labelStatus2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tableLayoutPanel5.SetColumnSpan(this.labelStatus2, 2);
            this.labelStatus2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStatus2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus2.Location = new System.Drawing.Point(295, 3);
            this.labelStatus2.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus2.Name = "labelStatus2";
            this.labelStatus2.Size = new System.Drawing.Size(140, 17);
            this.labelStatus2.TabIndex = 27;
            this.labelStatus2.Text = "State";
            this.labelStatus2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblState
            // 
            this.lblState.AutoEllipsis = true;
            this.lblState.AutoSize = true;
            this.lblState.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.SetColumnSpan(this.lblState, 2);
            this.lblState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblState.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblState.Location = new System.Drawing.Point(295, 26);
            this.lblState.Margin = new System.Windows.Forms.Padding(3);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(140, 17);
            this.lblState.TabIndex = 28;
            this.lblState.Text = "-";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelVal3
            // 
            this.labelVal3.AutoEllipsis = true;
            this.labelVal3.AutoSize = true;
            this.labelVal3.BackColor = System.Drawing.Color.White;
            this.labelVal3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel5.SetColumnSpan(this.labelVal3, 2);
            this.labelVal3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelVal3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVal3.Location = new System.Drawing.Point(295, 49);
            this.labelVal3.Margin = new System.Windows.Forms.Padding(3);
            this.labelVal3.Name = "labelVal3";
            this.labelVal3.Size = new System.Drawing.Size(140, 17);
            this.labelVal3.TabIndex = 28;
            this.labelVal3.Text = "-";
            this.labelVal3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvStepInfo
            // 
            this.dgvStepInfo.AllowUserToAddRows = false;
            this.dgvStepInfo.AllowUserToDeleteRows = false;
            this.dgvStepInfo.AllowUserToResizeColumns = false;
            this.dgvStepInfo.AllowUserToResizeRows = false;
            this.dgvStepInfo.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStepInfo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvStepInfo.ColumnHeadersHeight = 29;
            this.dgvStepInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStepInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11});
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStepInfo.DefaultCellStyle = dataGridViewCellStyle15;
            this.dgvStepInfo.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvStepInfo.Location = new System.Drawing.Point(878, 25);
            this.dgvStepInfo.Margin = new System.Windows.Forms.Padding(2);
            this.dgvStepInfo.Name = "dgvStepInfo";
            this.dgvStepInfo.ReadOnly = true;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStepInfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvStepInfo.RowHeadersVisible = false;
            this.dgvStepInfo.RowHeadersWidth = 51;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvStepInfo.RowsDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvStepInfo.RowTemplate.Height = 21;
            this.dgvStepInfo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvStepInfo.Size = new System.Drawing.Size(77, 19);
            this.dgvStepInfo.TabIndex = 51;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle12;
            this.dataGridViewTextBoxColumn8.HeaderText = "No";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn8.Width = 32;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn10.DefaultCellStyle = dataGridViewCellStyle13;
            this.dataGridViewTextBoxColumn10.HeaderText = "Step";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn10.Width = 41;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn11.DefaultCellStyle = dataGridViewCellStyle14;
            this.dataGridViewTextBoxColumn11.HeaderText = "State";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // labelStatus6
            // 
            this.labelStatus6.BackColor = System.Drawing.Color.White;
            this.labelStatus6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelStatus6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus6.Location = new System.Drawing.Point(1024, 26);
            this.labelStatus6.Margin = new System.Windows.Forms.Padding(3);
            this.labelStatus6.Name = "labelStatus6";
            this.labelStatus6.Size = new System.Drawing.Size(82, 17);
            this.labelStatus6.TabIndex = 27;
            this.labelStatus6.Text = "SVR";
            this.labelStatus6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelVal6
            // 
            this.labelVal6.AutoEllipsis = true;
            this.labelVal6.AutoSize = true;
            this.labelVal6.BackColor = System.Drawing.Color.White;
            this.labelVal6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelVal6.Location = new System.Drawing.Point(1024, 49);
            this.labelVal6.Margin = new System.Windows.Forms.Padding(3);
            this.labelVal6.Name = "labelVal6";
            this.labelVal6.Size = new System.Drawing.Size(13, 17);
            this.labelVal6.TabIndex = 28;
            this.labelVal6.Text = "-";
            this.labelVal6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerRealData
            // 
            this.timerRealData.Interval = 500;
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle18;
            this.dataGridViewTextBoxColumn1.HeaderText = "No.";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle19;
            this.dataGridViewTextBoxColumn2.HeaderText = "Step Name";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle20;
            this.dataGridViewTextBoxColumn3.HeaderText = "State";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ChamberStatusControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel5);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ChamberStatusControl";
            this.Size = new System.Drawing.Size(1173, 116);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStepInfo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label lbOperationStatus;
        private System.Windows.Forms.Label lbOperationMode;
        private System.Windows.Forms.Label lbOperationMode2;
        private System.Windows.Forms.Label labelStatus1;
        private System.Windows.Forms.Label labelStatus2;
        private System.Windows.Forms.Label labelStatus3;
        private System.Windows.Forms.Label labelStatus4;
        private System.Windows.Forms.Label labelStatus5;
        private System.Windows.Forms.Label labelStatus6;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label labelVal3;
        private System.Windows.Forms.Label lblTrayId;
        private System.Windows.Forms.Label lblDoorState;
        private System.Windows.Forms.Label labelVal6;
        private System.Windows.Forms.DataGridView dgvStepInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.Timer timerRealData;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.Label labelStatus7;
        private System.Windows.Forms.Label labelVal7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblOpMode;
    }
}
