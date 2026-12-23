
namespace Monitor.UserControls
{
    partial class SystemSettingControl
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
            this.tabSetting = new BCCustomControls.BCControls.BCTabControl();
            this.tpSystem = new System.Windows.Forms.TabPage();
            this.tpPreSettingControl = new System.Windows.Forms.TabPage();
            this.tpUser = new System.Windows.Forms.TabPage();
            this.tabSetting.SuspendLayout();
            this.tpSystem.SuspendLayout();
            this.tpUser.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1491, 455);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1491, 455);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // tabSetting
            // 
            this.tabSetting.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
            this.tabSetting.BackGroundColor = System.Drawing.Color.White;
            this.tabSetting.Controls.Add(this.tpSystem);
            this.tabSetting.Controls.Add(this.tpPreSettingControl);
            this.tabSetting.Controls.Add(this.tpUser);
            this.tabSetting.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabSetting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSetting.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabSetting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabSetting.Location = new System.Drawing.Point(0, 0);
            this.tabSetting.Name = "tabSetting";
            this.tabSetting.SelectedIndex = 0;
            this.tabSetting.Size = new System.Drawing.Size(1505, 493);
            this.tabSetting.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.tabSetting.TabIndex = 1;
            this.tabSetting.TextColor = System.Drawing.Color.LightSeaGreen;
            // 
            // tpSystem
            // 
            this.tpSystem.BackColor = System.Drawing.Color.White;
            this.tpSystem.Controls.Add(this.tableLayoutPanel1);
            this.tpSystem.Location = new System.Drawing.Point(4, 28);
            this.tpSystem.Name = "tpSystem";
            this.tpSystem.Padding = new System.Windows.Forms.Padding(3);
            this.tpSystem.Size = new System.Drawing.Size(1497, 461);
            this.tpSystem.TabIndex = 0;
            this.tpSystem.Text = "System";
            // 
            // tpPreSettingControl
            // 
            this.tpPreSettingControl.BackColor = System.Drawing.Color.White;
            this.tpPreSettingControl.Location = new System.Drawing.Point(4, 28);
            this.tpPreSettingControl.Name = "tpPreSettingControl";
            this.tpPreSettingControl.Padding = new System.Windows.Forms.Padding(3);
            this.tpPreSettingControl.Size = new System.Drawing.Size(1497, 461);
            this.tpPreSettingControl.TabIndex = 2;
            this.tpPreSettingControl.Text = "PreSetting";
            // 
            // tpUser
            // 
            this.tpUser.BackColor = System.Drawing.Color.White;
            this.tpUser.Controls.Add(this.tableLayoutPanel2);
            this.tpUser.Location = new System.Drawing.Point(4, 28);
            this.tpUser.Name = "tpUser";
            this.tpUser.Padding = new System.Windows.Forms.Padding(3);
            this.tpUser.Size = new System.Drawing.Size(1497, 461);
            this.tpUser.TabIndex = 1;
            this.tpUser.Text = "User";
            // 
            // SystemSettingControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabSetting);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "SystemSettingControl";
            this.Size = new System.Drawing.Size(1505, 493);
            this.Load += new System.EventHandler(this.SystemSettingControl_Load);
            this.tabSetting.ResumeLayout(false);
            this.tpSystem.ResumeLayout(false);
            this.tpUser.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private BCCustomControls.BCControls.BCTabControl tabSetting;
        private System.Windows.Forms.TabPage tpSystem;
        private System.Windows.Forms.TabPage tpUser;
        private System.Windows.Forms.TabPage tpPreSettingControl;
    }
}
