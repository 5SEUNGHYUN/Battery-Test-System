
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class AmbientFanTempControl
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
            this.pbAmbientFanTempGraphic = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbAmbientFanTempGraphic)).BeginInit();
            this.SuspendLayout();
            // 
            // pbAmbientFanTempGraphic
            // 
            this.pbAmbientFanTempGraphic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbAmbientFanTempGraphic.Image = global::Monitor.Properties.Resources.Ambient_Temp_Fan;
            this.pbAmbientFanTempGraphic.Location = new System.Drawing.Point(0, 0);
            this.pbAmbientFanTempGraphic.Name = "pbAmbientFanTempGraphic";
            this.pbAmbientFanTempGraphic.Size = new System.Drawing.Size(1000, 1000);
            this.pbAmbientFanTempGraphic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbAmbientFanTempGraphic.TabIndex = 0;
            this.pbAmbientFanTempGraphic.TabStop = false;
            this.pbAmbientFanTempGraphic.Paint += new System.Windows.Forms.PaintEventHandler(this.pbAmbientFanTempGraphic_Paint);
            // 
            // AmbientFanTempControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pbAmbientFanTempGraphic);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "AmbientFanTempControl";
            this.Size = new System.Drawing.Size(1000, 1000);
            ((System.ComponentModel.ISupportInitialize)(this.pbAmbientFanTempGraphic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbAmbientFanTempGraphic;
    }
}
