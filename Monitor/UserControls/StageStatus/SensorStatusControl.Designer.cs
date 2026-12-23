
using System;

namespace Monitor.UserControls
{
    partial class SensorStatusControl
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
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnManual = new System.Windows.Forms.Label();
            this.btnDMC = new System.Windows.Forms.Label();
            this.btnPackML = new System.Windows.Forms.Label();
            this.btnOperateEquipment = new System.Windows.Forms.Label();
            this.btnMaintenance = new System.Windows.Forms.Label();
            this.btnRealtimeChannel = new System.Windows.Forms.Label();
            this.btnMain = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerRealData
            // 
            this.timerRealData.Interval = 1000;
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 227F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1505, 493);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 11;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 2);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.320692F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.04458F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.115103F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.64138F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.786427F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 5.256155F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.314704F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.97605F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel2.Controls.Add(this.btnManual, 6, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnDMC, 5, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnPackML, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnOperateEquipment, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnMaintenance, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnRealtimeChannel, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnMain, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1, 1);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(1);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1503, 25);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnManual
            // 
            this.btnManual.AutoSize = true;
            this.btnManual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnManual.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManual.Location = new System.Drawing.Point(772, 3);
            this.btnManual.Margin = new System.Windows.Forms.Padding(3);
            this.btnManual.Name = "btnManual";
            this.btnManual.Size = new System.Drawing.Size(134, 19);
            this.btnManual.TabIndex = 3;
            this.btnManual.Text = "Manual Port";
            this.btnManual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnManual.Visible = false;
            this.btnManual.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // btnDMC
            // 
            this.btnDMC.AutoSize = true;
            this.btnDMC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDMC.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDMC.Location = new System.Drawing.Point(693, 3);
            this.btnDMC.Margin = new System.Windows.Forms.Padding(3);
            this.btnDMC.Name = "btnDMC";
            this.btnDMC.Size = new System.Drawing.Size(73, 19);
            this.btnDMC.TabIndex = 1;
            this.btnDMC.Text = "DMC";
            this.btnDMC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDMC.Visible = false;
            this.btnDMC.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // btnPackML
            // 
            this.btnPackML.AutoSize = true;
            this.btnPackML.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPackML.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPackML.Location = new System.Drawing.Point(591, 3);
            this.btnPackML.Margin = new System.Windows.Forms.Padding(3);
            this.btnPackML.Name = "btnPackML";
            this.btnPackML.Size = new System.Drawing.Size(96, 19);
            this.btnPackML.TabIndex = 1;
            this.btnPackML.Text = "PackML";
            this.btnPackML.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPackML.Visible = false;
            this.btnPackML.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // btnOperateEquipment
            // 
            this.btnOperateEquipment.AutoSize = true;
            this.btnOperateEquipment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOperateEquipment.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOperateEquipment.Location = new System.Drawing.Point(401, 3);
            this.btnOperateEquipment.Margin = new System.Windows.Forms.Padding(3);
            this.btnOperateEquipment.Name = "btnOperateEquipment";
            this.btnOperateEquipment.Size = new System.Drawing.Size(184, 19);
            this.btnOperateEquipment.TabIndex = 1;
            this.btnOperateEquipment.Text = "Operate Equipment";
            this.btnOperateEquipment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnOperateEquipment.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // btnMaintenance
            // 
            this.btnMaintenance.AutoSize = true;
            this.btnMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMaintenance.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaintenance.Location = new System.Drawing.Point(264, 3);
            this.btnMaintenance.Margin = new System.Windows.Forms.Padding(3);
            this.btnMaintenance.Name = "btnMaintenance";
            this.btnMaintenance.Size = new System.Drawing.Size(131, 19);
            this.btnMaintenance.TabIndex = 1;
            this.btnMaintenance.Text = "Maintenance";
            this.btnMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMaintenance.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // btnRealtimeChannel
            // 
            this.btnRealtimeChannel.AutoSize = true;
            this.btnRealtimeChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRealtimeChannel.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRealtimeChannel.Location = new System.Drawing.Point(98, 3);
            this.btnRealtimeChannel.Margin = new System.Windows.Forms.Padding(3);
            this.btnRealtimeChannel.Name = "btnRealtimeChannel";
            this.btnRealtimeChannel.Size = new System.Drawing.Size(160, 19);
            this.btnRealtimeChannel.TabIndex = 1;
            this.btnRealtimeChannel.Text = "Realtime Channel";
            this.btnRealtimeChannel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRealtimeChannel.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // btnMain
            // 
            this.btnMain.AutoSize = true;
            this.btnMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMain.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMain.Location = new System.Drawing.Point(3, 3);
            this.btnMain.Margin = new System.Windows.Forms.Padding(3);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(89, 19);
            this.btnMain.TabIndex = 1;
            this.btnMain.Text = "Main";
            this.btnMain.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMain.Click += new System.EventHandler(this.btnSelect1_Click);
            // 
            // SensorStatusControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "SensorStatusControl";
            this.Size = new System.Drawing.Size(1505, 493);
            this.Load += new System.EventHandler(this.SensorStatusControl_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        private void timerWndRecv_Tick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void timerWndCheck_Tick(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        
        private System.Windows.Forms.Timer timerRealData;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label btnRealtimeChannel;
        private System.Windows.Forms.Label btnMaintenance;
        private System.Windows.Forms.Label btnOperateEquipment;
        private System.Windows.Forms.Label btnPackML;
        private System.Windows.Forms.Label btnDMC;
        private System.Windows.Forms.Label btnManual;
        private System.Windows.Forms.Label btnMain;
    }
}
