
namespace Monitor.UserControls.StageStatus.SubControl
{
    partial class BoxViewControl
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
            this.cmsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmStageName = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAlarmOff = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReset = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPauseToStart = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPause = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiStop = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEmergencyStop = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiNextStep = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRealTime = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiResult = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOperation = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiChartView = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTelnet = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSBCLog = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiModeChange1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiModeChange2 = new System.Windows.Forms.ToolStripMenuItem();
            this.showAlarmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showInterlockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.timerRealData = new System.Windows.Forms.Timer(this.components);
            this.cmsMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1400, 640);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.tableLayoutPanel1_MouseUp);
            // 
            // cmsMenu
            // 
            this.cmsMenu.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.cmsMenu.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmsMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmStageName,
            this.toolStripSeparator1,
            this.toolStripMenuItem1,
            this.tsmiAlarmOff,
            this.tsmiReset,
            this.tsmiPauseToStart,
            this.tsmiPause,
            this.tsmiStop,
            this.tsmiEmergencyStop,
            this.tsmiNextStep,
            this.toolStripSeparator2,
            this.toolStripMenuItem7,
            this.tsmiRealTime,
            this.tsmiResult,
            this.tsmiOperation,
            this.tsmiChartView,
            this.toolStripSeparator3,
            this.toolStripMenuItem2,
            this.tsmiTelnet,
            this.tsmiSBCLog,
            this.toolStripSeparator4,
            this.toolStripMenuItem6,
            this.tsmiModeChange1,
            this.tsmiModeChange2,
            this.showAlarmToolStripMenuItem,
            this.showInterlockToolStripMenuItem});
            this.cmsMenu.Name = "contextMenuStrip1";
            this.cmsMenu.Size = new System.Drawing.Size(301, 820);
            this.cmsMenu.Opening += new System.ComponentModel.CancelEventHandler(this.cmsMenu_Opening);
            // 
            // tsmStageName
            // 
            this.tsmStageName.Enabled = false;
            this.tsmStageName.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmStageName.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmStageName.Name = "tsmStageName";
            this.tsmStageName.Size = new System.Drawing.Size(300, 36);
            this.tsmStageName.Text = "Stage Name";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripSeparator1.ForeColor = System.Drawing.SystemColors.Control;
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(297, 6);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Enabled = false;
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem1.ForeColor = System.Drawing.SystemColors.Control;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(300, 36);
            this.toolStripMenuItem1.Text = "Operation";
            // 
            // tsmiAlarmOff
            // 
            this.tsmiAlarmOff.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiAlarmOff.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiAlarmOff.Name = "tsmiAlarmOff";
            this.tsmiAlarmOff.Size = new System.Drawing.Size(300, 36);
            this.tsmiAlarmOff.Text = "Alarm Off";
            this.tsmiAlarmOff.Click += new System.EventHandler(this.Operation_Click);
            // 
            // tsmiReset
            // 
            this.tsmiReset.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiReset.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiReset.Name = "tsmiReset";
            this.tsmiReset.Size = new System.Drawing.Size(300, 36);
            this.tsmiReset.Text = "Reset";
            this.tsmiReset.Click += new System.EventHandler(this.Operation_Click);
            // 
            // tsmiPauseToStart
            // 
            this.tsmiPauseToStart.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiPauseToStart.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiPauseToStart.Name = "tsmiPauseToStart";
            this.tsmiPauseToStart.Size = new System.Drawing.Size(300, 36);
            this.tsmiPauseToStart.Text = "Continue";
            this.tsmiPauseToStart.Click += new System.EventHandler(this.Operation_Click);
            // 
            // tsmiPause
            // 
            this.tsmiPause.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiPause.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiPause.Name = "tsmiPause";
            this.tsmiPause.Size = new System.Drawing.Size(300, 36);
            this.tsmiPause.Text = "Pause";
            this.tsmiPause.Click += new System.EventHandler(this.Operation_Click);
            // 
            // tsmiStop
            // 
            this.tsmiStop.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiStop.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiStop.Name = "tsmiStop";
            this.tsmiStop.Size = new System.Drawing.Size(300, 36);
            this.tsmiStop.Text = "Stop";
            this.tsmiStop.Click += new System.EventHandler(this.Operation_Click);
            // 
            // tsmiEmergencyStop
            // 
            this.tsmiEmergencyStop.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiEmergencyStop.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiEmergencyStop.Name = "tsmiEmergencyStop";
            this.tsmiEmergencyStop.Size = new System.Drawing.Size(300, 36);
            this.tsmiEmergencyStop.Text = "Emergency Stop";
            this.tsmiEmergencyStop.Click += new System.EventHandler(this.Operation_Click);
            // 
            // tsmiNextStep
            // 
            this.tsmiNextStep.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiNextStep.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiNextStep.Name = "tsmiNextStep";
            this.tsmiNextStep.Size = new System.Drawing.Size(300, 36);
            this.tsmiNextStep.Text = "Next Step";
            this.tsmiNextStep.Click += new System.EventHandler(this.Operation_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.BackColor = System.Drawing.SystemColors.Control;
            this.toolStripSeparator2.ForeColor = System.Drawing.SystemColors.Control;
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(297, 6);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Enabled = false;
            this.toolStripMenuItem7.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem7.ForeColor = System.Drawing.SystemColors.Control;
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(300, 36);
            this.toolStripMenuItem7.Text = "Screen";
            // 
            // tsmiRealTime
            // 
            this.tsmiRealTime.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiRealTime.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiRealTime.Name = "tsmiRealTime";
            this.tsmiRealTime.Size = new System.Drawing.Size(300, 36);
            this.tsmiRealTime.Text = "RealTime Channel";
            this.tsmiRealTime.Click += new System.EventHandler(this.Screen_Click);
            // 
            // tsmiResult
            // 
            this.tsmiResult.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiResult.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiResult.Name = "tsmiResult";
            this.tsmiResult.Size = new System.Drawing.Size(300, 36);
            this.tsmiResult.Text = "Result Data";
            this.tsmiResult.Click += new System.EventHandler(this.Screen_Click);
            // 
            // tsmiOperation
            // 
            this.tsmiOperation.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiOperation.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiOperation.Name = "tsmiOperation";
            this.tsmiOperation.Size = new System.Drawing.Size(300, 36);
            this.tsmiOperation.Text = "Manual Operation";
            this.tsmiOperation.Click += new System.EventHandler(this.Screen_Click);
            // 
            // tsmiChartView
            // 
            this.tsmiChartView.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiChartView.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiChartView.Name = "tsmiChartView";
            this.tsmiChartView.Size = new System.Drawing.Size(300, 36);
            this.tsmiChartView.Text = "Graph View";
            this.tsmiChartView.Click += new System.EventHandler(this.Screen_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(297, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Enabled = false;
            this.toolStripMenuItem2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem2.ForeColor = System.Drawing.SystemColors.Control;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(300, 36);
            this.toolStripMenuItem2.Text = "SBC Remote";
            // 
            // tsmiTelnet
            // 
            this.tsmiTelnet.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiTelnet.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiTelnet.Name = "tsmiTelnet";
            this.tsmiTelnet.Size = new System.Drawing.Size(300, 36);
            this.tsmiTelnet.Text = "Telnet Connect";
            this.tsmiTelnet.Click += new System.EventHandler(this.SBCRemote_Click);
            // 
            // tsmiSBCLog
            // 
            this.tsmiSBCLog.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiSBCLog.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiSBCLog.Name = "tsmiSBCLog";
            this.tsmiSBCLog.Size = new System.Drawing.Size(300, 36);
            this.tsmiSBCLog.Text = "SBC Log Download";
            this.tsmiSBCLog.Click += new System.EventHandler(this.SBCRemote_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(297, 6);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Enabled = false;
            this.toolStripMenuItem6.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripMenuItem6.ForeColor = System.Drawing.SystemColors.Control;
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(300, 36);
            this.toolStripMenuItem6.Text = "Mode Change";
            // 
            // tsmiModeChange1
            // 
            this.tsmiModeChange1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiModeChange1.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiModeChange1.Name = "tsmiModeChange1";
            this.tsmiModeChange1.Size = new System.Drawing.Size(300, 36);
            this.tsmiModeChange1.Text = "Production Mode";
            this.tsmiModeChange1.Click += new System.EventHandler(this.ModeChange_Click);
            // 
            // tsmiModeChange2
            // 
            this.tsmiModeChange2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmiModeChange2.ForeColor = System.Drawing.SystemColors.Control;
            this.tsmiModeChange2.Name = "tsmiModeChange2";
            this.tsmiModeChange2.Size = new System.Drawing.Size(300, 36);
            this.tsmiModeChange2.Text = "Manual Mode";
            this.tsmiModeChange2.Click += new System.EventHandler(this.ModeChange_Click);
            // 
            // showAlarmToolStripMenuItem
            // 
            this.showAlarmToolStripMenuItem.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showAlarmToolStripMenuItem.ForeColor = System.Drawing.Color.Red;
            this.showAlarmToolStripMenuItem.Name = "showAlarmToolStripMenuItem";
            this.showAlarmToolStripMenuItem.Size = new System.Drawing.Size(300, 36);
            this.showAlarmToolStripMenuItem.Text = "Show Alarm";
            this.showAlarmToolStripMenuItem.Click += new System.EventHandler(this.showAlarmToolStripMenuItem_Click);
            // 
            // showInterlockToolStripMenuItem
            // 
            this.showInterlockToolStripMenuItem.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showInterlockToolStripMenuItem.ForeColor = System.Drawing.Color.Yellow;
            this.showInterlockToolStripMenuItem.Name = "showInterlockToolStripMenuItem";
            this.showInterlockToolStripMenuItem.Size = new System.Drawing.Size(300, 36);
            this.showInterlockToolStripMenuItem.Text = "Show Interlock";
            this.showInterlockToolStripMenuItem.Click += new System.EventHandler(this.showInterlockToolStripMenuItem_Click);
            // 
            // timerRealData
            // 
            this.timerRealData.Interval = 1000;
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // BoxViewControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "BoxViewControl";
            this.Size = new System.Drawing.Size(1400, 640);
            this.cmsMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ContextMenuStrip cmsMenu;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlarmOff;
        private System.Windows.Forms.ToolStripMenuItem tsmiReset;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiPauseToStart;
        private System.Windows.Forms.ToolStripMenuItem tsmiPause;
        private System.Windows.Forms.ToolStripMenuItem tsmiStop;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem7;
        private System.Windows.Forms.ToolStripMenuItem tsmiRealTime;
        private System.Windows.Forms.ToolStripMenuItem tsmiResult;
        private System.Windows.Forms.ToolStripMenuItem tsmiOperation;
        private System.Windows.Forms.ToolStripMenuItem tsmiChartView;
        private System.Windows.Forms.ToolStripMenuItem tsmiEmergencyStop;
        private System.Windows.Forms.ToolStripMenuItem tsmiNextStep;
        private System.Windows.Forms.ToolStripMenuItem tsmStageName;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem tsmiTelnet;
        private System.Windows.Forms.ToolStripMenuItem tsmiSBCLog;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem tsmiModeChange1;
        private System.Windows.Forms.ToolStripMenuItem tsmiModeChange2;
        private System.Windows.Forms.Timer timerRealData;
        private System.Windows.Forms.ToolStripMenuItem showAlarmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showInterlockToolStripMenuItem;
    }
}
