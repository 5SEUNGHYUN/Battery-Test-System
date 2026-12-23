
namespace Monitor.UserControls.StageStatus
{
    partial class PackMLControl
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
            this.packMLControl1 = new BCCustomControls.BCControls.BCPackMLControl();
            this.SuspendLayout();
            // 
            // timerRealData
            // 
            this.timerRealData.Interval = 1000;
            this.timerRealData.Tick += new System.EventHandler(this.timerRealData_Tick);
            // 
            // packMLControl1
            // 
            this.packMLControl1.AbortedColor = System.Drawing.Color.Red;
            this.packMLControl1.AutoSize = true;
            this.packMLControl1.CompleteColor = System.Drawing.Color.DeepSkyBlue;
            this.packMLControl1.CurrentStatus = BCCustomControls.BCControls.BCPackMLControl.eSTATUS.STOPPED;
            this.packMLControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.packMLControl1.ExecuteColor = System.Drawing.Color.LimeGreen;
            this.packMLControl1.HeldColor = System.Drawing.Color.Red;
            this.packMLControl1.IdleColor = System.Drawing.Color.DeepSkyBlue;
            this.packMLControl1.Location = new System.Drawing.Point(0, 0);
            this.packMLControl1.Name = "packMLControl1";
            this.packMLControl1.ProductMode = BCCustomControls.BCControls.BCPackMLControl.eMODE.PRODUCTION;
            this.packMLControl1.Size = new System.Drawing.Size(1400, 640);
            this.packMLControl1.StoppedColor = System.Drawing.Color.DeepSkyBlue;
            this.packMLControl1.SuspendedColor = System.Drawing.Color.DarkOrange;
            this.packMLControl1.TabIndex = 0;
            // 
            // PackMLControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.packMLControl1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "PackMLControl";
            this.Size = new System.Drawing.Size(1400, 640);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerRealData;
        private BCCustomControls.BCControls.BCPackMLControl packMLControl1;
    }
}
