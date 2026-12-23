
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class BatteryAmbientFanControl_New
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnBatteryFanCtl = new System.Windows.Forms.Label();
            this.btnAmbientFanCtl = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 200);
            this.panel1.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(220, 200);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnBatteryFanCtl, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnAmbientFanCtl, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1, 1);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(1);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(218, 28);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnBatteryFanCtl
            // 
            this.btnBatteryFanCtl.AutoSize = true;
            this.btnBatteryFanCtl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBatteryFanCtl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnBatteryFanCtl.Location = new System.Drawing.Point(3, 3);
            this.btnBatteryFanCtl.Margin = new System.Windows.Forms.Padding(3);
            this.btnBatteryFanCtl.MinimumSize = new System.Drawing.Size(50, 22);
            this.btnBatteryFanCtl.Name = "btnBatteryFanCtl";
            this.btnBatteryFanCtl.Size = new System.Drawing.Size(103, 22);
            this.btnBatteryFanCtl.TabIndex = 1;
            this.btnBatteryFanCtl.Text = "Battery Fan";
            this.btnBatteryFanCtl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBatteryFanCtl.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnAmbientFanCtl
            // 
            this.btnAmbientFanCtl.AutoSize = true;
            this.btnAmbientFanCtl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAmbientFanCtl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAmbientFanCtl.Location = new System.Drawing.Point(112, 3);
            this.btnAmbientFanCtl.Margin = new System.Windows.Forms.Padding(3);
            this.btnAmbientFanCtl.MinimumSize = new System.Drawing.Size(50, 22);
            this.btnAmbientFanCtl.Name = "btnAmbientFanCtl";
            this.btnAmbientFanCtl.Size = new System.Drawing.Size(103, 22);
            this.btnAmbientFanCtl.TabIndex = 1;
            this.btnAmbientFanCtl.Text = "Ambient Fan";
            this.btnAmbientFanCtl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAmbientFanCtl.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // BatteryAmbientFanControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.panel1);
            this.Name = "BatteryAmbientFanControl_New";
            this.Size = new System.Drawing.Size(220, 200);
            this.Load += new System.EventHandler(this.BatteryAmbientFanControl_New_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label btnBatteryFanCtl;
        private System.Windows.Forms.Label btnAmbientFanCtl;
    }
}
