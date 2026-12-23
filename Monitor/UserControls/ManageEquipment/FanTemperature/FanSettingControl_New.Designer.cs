
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class FanSettingControl_New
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnFanCtl = new System.Windows.Forms.Label();
            this.btnFanManualCtl = new System.Windows.Forms.Label();
            this.btnTempOffset = new System.Windows.Forms.Label();
            this.btnWaterCoolingCtl = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(490, 486);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.84426F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.0082F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.84426F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 29.11647F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Controls.Add(this.btnFanCtl, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnWaterCoolingCtl, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnTempOffset, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnFanManualCtl, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1, 1);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(1);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(488, 28);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnFanCtl
            // 
            this.btnFanCtl.AutoSize = true;
            this.btnFanCtl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanCtl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnFanCtl.Location = new System.Drawing.Point(134, 3);
            this.btnFanCtl.Margin = new System.Windows.Forms.Padding(3);
            this.btnFanCtl.MinimumSize = new System.Drawing.Size(50, 22);
            this.btnFanCtl.Name = "btnFanCtl";
            this.btnFanCtl.Size = new System.Drawing.Size(77, 22);
            this.btnFanCtl.TabIndex = 1;
            this.btnFanCtl.Text = "Fan Control";
            this.btnFanCtl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFanCtl.Visible = false;
            this.btnFanCtl.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnFanManualCtl
            // 
            this.btnFanManualCtl.AutoSize = true;
            this.btnFanManualCtl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanManualCtl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnFanManualCtl.Location = new System.Drawing.Point(217, 3);
            this.btnFanManualCtl.Margin = new System.Windows.Forms.Padding(3);
            this.btnFanManualCtl.MinimumSize = new System.Drawing.Size(50, 22);
            this.btnFanManualCtl.Name = "btnFanManualCtl";
            this.btnFanManualCtl.Size = new System.Drawing.Size(125, 22);
            this.btnFanManualCtl.TabIndex = 1;
            this.btnFanManualCtl.Text = "Fan Manual Control";
            this.btnFanManualCtl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFanManualCtl.Visible = false;
            this.btnFanManualCtl.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnTempOffset
            // 
            this.btnTempOffset.AutoSize = true;
            this.btnTempOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTempOffset.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnTempOffset.Location = new System.Drawing.Point(3, 3);
            this.btnTempOffset.Margin = new System.Windows.Forms.Padding(3);
            this.btnTempOffset.MinimumSize = new System.Drawing.Size(50, 22);
            this.btnTempOffset.Name = "btnTempOffset";
            this.btnTempOffset.Size = new System.Drawing.Size(125, 22);
            this.btnTempOffset.TabIndex = 1;
            this.btnTempOffset.Text = "Temperature Offset";
            this.btnTempOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTempOffset.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnWaterCoolingCtl
            // 
            this.btnWaterCoolingCtl.AutoSize = true;
            this.btnWaterCoolingCtl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWaterCoolingCtl.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnWaterCoolingCtl.Location = new System.Drawing.Point(348, 3);
            this.btnWaterCoolingCtl.Margin = new System.Windows.Forms.Padding(3);
            this.btnWaterCoolingCtl.MinimumSize = new System.Drawing.Size(50, 22);
            this.btnWaterCoolingCtl.Name = "btnWaterCoolingCtl";
            this.btnWaterCoolingCtl.Size = new System.Drawing.Size(137, 22);
            this.btnWaterCoolingCtl.TabIndex = 1;
            this.btnWaterCoolingCtl.Text = "WaterCooling Control";
            this.btnWaterCoolingCtl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnWaterCoolingCtl.Visible = false;
            this.btnWaterCoolingCtl.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(490, 486);
            this.panel1.TabIndex = 2;
            // 
            // FanSettingControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.panel1);
            this.Name = "FanSettingControl_New";
            this.Size = new System.Drawing.Size(490, 486);
            this.Load += new System.EventHandler(this.FanSettingControl_New_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label btnFanCtl;
        private System.Windows.Forms.Label btnFanManualCtl;
        private System.Windows.Forms.Label btnTempOffset;
        private System.Windows.Forms.Label btnWaterCoolingCtl;
        private System.Windows.Forms.Panel panel1;
    }
}
