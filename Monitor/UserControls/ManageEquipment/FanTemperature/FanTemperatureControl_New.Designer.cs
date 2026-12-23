
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class FanTemperatureControl_New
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
            this.tableLayoutPanel14 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel15 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnFanStatusDefault = new BCCustomControls.BCControls.BCButton();
            this.label28 = new System.Windows.Forms.Label();
            this.btnFanStatusOff = new BCCustomControls.BCControls.BCButton();
            this.btnFanStatusOn = new BCCustomControls.BCControls.BCButton();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel14.SuspendLayout();
            this.tableLayoutPanel15.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel14
            // 
            this.tableLayoutPanel14.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel14.ColumnCount = 3;
            this.tableLayoutPanel14.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel14.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34.2F));
            this.tableLayoutPanel14.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.8F));
            this.tableLayoutPanel14.Controls.Add(this.tableLayoutPanel15, 1, 0);
            this.tableLayoutPanel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel14.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel14.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.tableLayoutPanel14.Name = "tableLayoutPanel14";
            this.tableLayoutPanel14.RowCount = 1;
            this.tableLayoutPanel14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel14.Size = new System.Drawing.Size(1500, 500);
            this.tableLayoutPanel14.TabIndex = 2;
            // 
            // tableLayoutPanel15
            // 
            this.tableLayoutPanel15.AutoScroll = true;
            this.tableLayoutPanel15.ColumnCount = 1;
            this.tableLayoutPanel15.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel15.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel15.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tableLayoutPanel15.Location = new System.Drawing.Point(228, 3);
            this.tableLayoutPanel15.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.tableLayoutPanel15.Name = "tableLayoutPanel15";
            this.tableLayoutPanel15.RowCount = 2;
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel15.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel15.Size = new System.Drawing.Size(507, 497);
            this.tableLayoutPanel15.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.btnFanStatusDefault, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.label28, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnFanStatusOff, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnFanStatusOn, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(507, 70);
            this.tableLayoutPanel1.TabIndex = 47;
            // 
            // btnFanStatusDefault
            // 
            this.btnFanStatusDefault.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanStatusDefault.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanStatusDefault.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnFanStatusDefault.BorderRadius = 5;
            this.btnFanStatusDefault.BorderSize = 0;
            this.btnFanStatusDefault.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFanStatusDefault.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanStatusDefault.FbOffColor = System.Drawing.Color.Silver;
            this.btnFanStatusDefault.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnFanStatusDefault.FlatAppearance.BorderSize = 0;
            this.btnFanStatusDefault.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFanStatusDefault.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanStatusDefault.ForeColor = System.Drawing.Color.White;
            this.btnFanStatusDefault.Location = new System.Drawing.Point(342, 39);
            this.btnFanStatusDefault.Margin = new System.Windows.Forms.Padding(4);
            this.btnFanStatusDefault.Name = "btnFanStatusDefault";
            this.btnFanStatusDefault.Size = new System.Drawing.Size(161, 27);
            this.btnFanStatusDefault.TabIndex = 38;
            this.btnFanStatusDefault.Text = "Default";
            this.btnFanStatusDefault.TextColor = System.Drawing.Color.White;
            this.btnFanStatusDefault.UseVisualStyleBackColor = false;
            this.btnFanStatusDefault.Visible = false;
            this.btnFanStatusDefault.Click += new System.EventHandler(this.btnFanStatusDefault_Click);
            // 
            // label28
            // 
            this.label28.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label28.Location = new System.Drawing.Point(4, 4);
            this.label28.Margin = new System.Windows.Forms.Padding(4);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(161, 27);
            this.label28.TabIndex = 28;
            this.label28.Text = "Fan Status";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label28.Visible = false;
            // 
            // btnFanStatusOff
            // 
            this.btnFanStatusOff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanStatusOff.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanStatusOff.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnFanStatusOff.BorderRadius = 5;
            this.btnFanStatusOff.BorderSize = 0;
            this.btnFanStatusOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFanStatusOff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanStatusOff.FbOffColor = System.Drawing.Color.Silver;
            this.btnFanStatusOff.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnFanStatusOff.FlatAppearance.BorderSize = 0;
            this.btnFanStatusOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFanStatusOff.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanStatusOff.ForeColor = System.Drawing.Color.White;
            this.btnFanStatusOff.Location = new System.Drawing.Point(173, 39);
            this.btnFanStatusOff.Margin = new System.Windows.Forms.Padding(4);
            this.btnFanStatusOff.Name = "btnFanStatusOff";
            this.btnFanStatusOff.Size = new System.Drawing.Size(161, 27);
            this.btnFanStatusOff.TabIndex = 37;
            this.btnFanStatusOff.Text = "Off";
            this.btnFanStatusOff.TextColor = System.Drawing.Color.White;
            this.btnFanStatusOff.UseVisualStyleBackColor = false;
            this.btnFanStatusOff.Visible = false;
            this.btnFanStatusOff.Click += new System.EventHandler(this.btnFanStatusOff_Click);
            // 
            // btnFanStatusOn
            // 
            this.btnFanStatusOn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanStatusOn.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnFanStatusOn.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnFanStatusOn.BorderRadius = 5;
            this.btnFanStatusOn.BorderSize = 0;
            this.btnFanStatusOn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFanStatusOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFanStatusOn.FbOffColor = System.Drawing.Color.Silver;
            this.btnFanStatusOn.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnFanStatusOn.FlatAppearance.BorderSize = 0;
            this.btnFanStatusOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFanStatusOn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFanStatusOn.ForeColor = System.Drawing.Color.White;
            this.btnFanStatusOn.Location = new System.Drawing.Point(4, 39);
            this.btnFanStatusOn.Margin = new System.Windows.Forms.Padding(4);
            this.btnFanStatusOn.Name = "btnFanStatusOn";
            this.btnFanStatusOn.Size = new System.Drawing.Size(161, 27);
            this.btnFanStatusOn.TabIndex = 36;
            this.btnFanStatusOn.Text = "On";
            this.btnFanStatusOn.TextColor = System.Drawing.Color.White;
            this.btnFanStatusOn.UseVisualStyleBackColor = false;
            this.btnFanStatusOn.Visible = false;
            this.btnFanStatusOn.Click += new System.EventHandler(this.btnFanStatusOn_Click);
            // 
            // timerRealData
            // 
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // FanTemperatureControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel14);
            this.Name = "FanTemperatureControl_New";
            this.Size = new System.Drawing.Size(1500, 500);
            this.Load += new System.EventHandler(this.FanTemperatureControl_New_Load);
            this.tableLayoutPanel14.ResumeLayout(false);
            this.tableLayoutPanel15.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel14;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel15;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private BCCustomControls.BCControls.BCButton btnFanStatusDefault;
        private System.Windows.Forms.Label label28;
        private BCCustomControls.BCControls.BCButton btnFanStatusOff;
        private BCCustomControls.BCControls.BCButton btnFanStatusOn;
        private System.Windows.Forms.Timer timerRealData;
    }
}
