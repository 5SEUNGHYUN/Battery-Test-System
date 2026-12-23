
namespace Monitor.UserControls.StageStatus.SubControl
{
    partial class ChamberInfoControl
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
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.btnRTProcessInfo = new System.Windows.Forms.Button();
            this.btnCapture = new System.Windows.Forms.Button();
            this.btnLoadResultData = new System.Windows.Forms.Button();
            this.btnRTCodeList = new System.Windows.Forms.Button();
            this.btnColorChange = new System.Windows.Forms.Button();
            this.btnRealtimeChart = new System.Windows.Forms.Button();
            this.btnHVMonitor = new System.Windows.Forms.Button();
            this.tableLayoutPanel10.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel10.ColumnCount = 2;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel10.Controls.Add(this.btnRTProcessInfo, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.btnCapture, 0, 1);
            this.tableLayoutPanel10.Controls.Add(this.btnLoadResultData, 0, 2);
            this.tableLayoutPanel10.Controls.Add(this.btnRTCodeList, 1, 3);
            this.tableLayoutPanel10.Controls.Add(this.btnColorChange, 1, 0);
            this.tableLayoutPanel10.Controls.Add(this.btnRealtimeChart, 1, 1);
            this.tableLayoutPanel10.Controls.Add(this.btnHVMonitor, 1, 2);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel10.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel10.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 4;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(351, 122);
            this.tableLayoutPanel10.TabIndex = 1;
            // 
            // btnRTProcessInfo
            // 
            this.btnRTProcessInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRTProcessInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRTProcessInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTProcessInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRTProcessInfo.ForeColor = System.Drawing.Color.White;
            this.btnRTProcessInfo.Location = new System.Drawing.Point(1, 1);
            this.btnRTProcessInfo.Margin = new System.Windows.Forms.Padding(1);
            this.btnRTProcessInfo.Name = "btnRTProcessInfo";
            this.btnRTProcessInfo.Size = new System.Drawing.Size(173, 28);
            this.btnRTProcessInfo.TabIndex = 39;
            this.btnRTProcessInfo.Text = "Recipe Info";
            this.btnRTProcessInfo.UseVisualStyleBackColor = false;
            this.btnRTProcessInfo.Click += new System.EventHandler(this.btnProcessInfo_Click);
            // 
            // btnCapture
            // 
            this.btnCapture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnCapture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapture.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapture.ForeColor = System.Drawing.Color.White;
            this.btnCapture.Location = new System.Drawing.Point(1, 31);
            this.btnCapture.Margin = new System.Windows.Forms.Padding(1);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(173, 28);
            this.btnCapture.TabIndex = 52;
            this.btnCapture.Text = "Capture(*.csv)";
            this.btnCapture.UseVisualStyleBackColor = false;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // btnLoadResultData
            // 
            this.btnLoadResultData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnLoadResultData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoadResultData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadResultData.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadResultData.ForeColor = System.Drawing.Color.White;
            this.btnLoadResultData.Location = new System.Drawing.Point(1, 61);
            this.btnLoadResultData.Margin = new System.Windows.Forms.Padding(1);
            this.btnLoadResultData.Name = "btnLoadResultData";
            this.btnLoadResultData.Size = new System.Drawing.Size(173, 28);
            this.btnLoadResultData.TabIndex = 51;
            this.btnLoadResultData.Text = "Load Result Data";
            this.btnLoadResultData.UseVisualStyleBackColor = false;
            this.btnLoadResultData.Visible = false;
            this.btnLoadResultData.Click += new System.EventHandler(this.btnLoadResultData_Click);
            // 
            // btnRTCodeList
            // 
            this.btnRTCodeList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRTCodeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRTCodeList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTCodeList.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRTCodeList.ForeColor = System.Drawing.Color.White;
            this.btnRTCodeList.Location = new System.Drawing.Point(176, 91);
            this.btnRTCodeList.Margin = new System.Windows.Forms.Padding(1);
            this.btnRTCodeList.Name = "btnRTCodeList";
            this.btnRTCodeList.Size = new System.Drawing.Size(174, 30);
            this.btnRTCodeList.TabIndex = 38;
            this.btnRTCodeList.Text = "Code List";
            this.btnRTCodeList.UseVisualStyleBackColor = false;
            this.btnRTCodeList.Visible = false;
            this.btnRTCodeList.Click += new System.EventHandler(this.btnRTCodeList_Click);
            // 
            // btnColorChange
            // 
            this.btnColorChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnColorChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnColorChange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnColorChange.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnColorChange.ForeColor = System.Drawing.Color.White;
            this.btnColorChange.Location = new System.Drawing.Point(176, 1);
            this.btnColorChange.Margin = new System.Windows.Forms.Padding(1);
            this.btnColorChange.Name = "btnColorChange";
            this.btnColorChange.Size = new System.Drawing.Size(174, 28);
            this.btnColorChange.TabIndex = 49;
            this.btnColorChange.Text = "Display Color Setting";
            this.btnColorChange.UseVisualStyleBackColor = false;
            this.btnColorChange.Click += new System.EventHandler(this.btnColorChange_Click);
            // 
            // btnRealtimeChart
            // 
            this.btnRealtimeChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRealtimeChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRealtimeChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRealtimeChart.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRealtimeChart.ForeColor = System.Drawing.Color.White;
            this.btnRealtimeChart.Location = new System.Drawing.Point(176, 31);
            this.btnRealtimeChart.Margin = new System.Windows.Forms.Padding(1);
            this.btnRealtimeChart.Name = "btnRealtimeChart";
            this.btnRealtimeChart.Size = new System.Drawing.Size(174, 28);
            this.btnRealtimeChart.TabIndex = 40;
            this.btnRealtimeChart.Text = "RealTime Chart";
            this.btnRealtimeChart.UseVisualStyleBackColor = false;
            this.btnRealtimeChart.Click += new System.EventHandler(this.btnRealtimeChart_Click);
            // 
            // btnHVMonitor
            // 
            this.btnHVMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnHVMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHVMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHVMonitor.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHVMonitor.ForeColor = System.Drawing.Color.White;
            this.btnHVMonitor.Location = new System.Drawing.Point(176, 61);
            this.btnHVMonitor.Margin = new System.Windows.Forms.Padding(1);
            this.btnHVMonitor.Name = "btnHVMonitor";
            this.btnHVMonitor.Size = new System.Drawing.Size(174, 28);
            this.btnHVMonitor.TabIndex = 2;
            this.btnHVMonitor.Text = "HV Monitoring";
            this.btnHVMonitor.UseVisualStyleBackColor = false;
            this.btnHVMonitor.Click += new System.EventHandler(this.btnHVMonitor_Click);
            // 
            // ChamberInfoControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel10);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ChamberInfoControl";
            this.Size = new System.Drawing.Size(351, 122);
            this.tableLayoutPanel10.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        private System.Windows.Forms.Button btnRTProcessInfo;
        private System.Windows.Forms.Button btnRTCodeList;
        private System.Windows.Forms.Button btnRealtimeChart;
        private System.Windows.Forms.Button btnColorChange;
        private System.Windows.Forms.Button btnHVMonitor;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Button btnLoadResultData;
    }
}
