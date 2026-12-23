
namespace Monitor.UserControls.ManageEquipment
{
    partial class FacilityManagementControl_New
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnFanSetting = new System.Windows.Forms.Label();
            this.btnFanTemp = new System.Windows.Forms.Label();
            this.btnWireCheck = new System.Windows.Forms.Label();
            this.btnCalibration = new System.Windows.Forms.Label();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 227F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1505, 493);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 2);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.586826F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.30472F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.852961F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9.04857F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.14038F));
            this.tableLayoutPanel2.Controls.Add(this.btnFanSetting, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnWireCheck, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnFanTemp, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCalibration, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1, 1);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(1);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1503, 27);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnFanSetting
            // 
            this.btnFanSetting.AutoSize = true;
            this.btnFanSetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanSetting.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanSetting.Location = new System.Drawing.Point(102, 3);
            this.btnFanSetting.Margin = new System.Windows.Forms.Padding(3);
            this.btnFanSetting.Name = "btnFanSetting";
            this.btnFanSetting.Size = new System.Drawing.Size(209, 21);
            this.btnFanSetting.TabIndex = 1;
            this.btnFanSetting.Text = "Fan Temperature && Setting";
            this.btnFanSetting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFanSetting.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnFanTemp
            // 
            this.btnFanTemp.AutoSize = true;
            this.btnFanTemp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanTemp.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanTemp.Location = new System.Drawing.Point(420, 3);
            this.btnFanTemp.Margin = new System.Windows.Forms.Padding(3);
            this.btnFanTemp.Name = "btnFanTemp";
            this.btnFanTemp.Size = new System.Drawing.Size(130, 21);
            this.btnFanTemp.TabIndex = 1;
            this.btnFanTemp.Text = "Fan Temperature";
            this.btnFanTemp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFanTemp.Visible = false;
            this.btnFanTemp.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnWireCheck
            // 
            this.btnWireCheck.AutoSize = true;
            this.btnWireCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWireCheck.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWireCheck.Location = new System.Drawing.Point(3, 3);
            this.btnWireCheck.Margin = new System.Windows.Forms.Padding(3);
            this.btnWireCheck.Name = "btnWireCheck";
            this.btnWireCheck.Size = new System.Drawing.Size(93, 21);
            this.btnWireCheck.TabIndex = 1;
            this.btnWireCheck.Text = "Wire Chk.";
            this.btnWireCheck.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWireCheck.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnCalibration
            // 
            this.btnCalibration.AutoSize = true;
            this.btnCalibration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCalibration.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalibration.Location = new System.Drawing.Point(317, 3);
            this.btnCalibration.Margin = new System.Windows.Forms.Padding(3);
            this.btnCalibration.Name = "btnCalibration";
            this.btnCalibration.Size = new System.Drawing.Size(97, 21);
            this.btnCalibration.TabIndex = 1;
            this.btnCalibration.Text = "Calibration";
            this.btnCalibration.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCalibration.Visible = false;
            this.btnCalibration.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // timerRealData
            // 
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // FacilityManagementControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FacilityManagementControl_New";
            this.Size = new System.Drawing.Size(1505, 493);
            this.Load += new System.EventHandler(this.FacilityManagementControl_New_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label btnCalibration;
        private System.Windows.Forms.Label btnWireCheck;
        private System.Windows.Forms.Label btnFanSetting;
        private System.Windows.Forms.Label btnFanTemp;
        private System.Windows.Forms.Timer timerRealData;
    }
}
