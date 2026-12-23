
namespace Monitor.UserControls.SearchData
{
    partial class DataViewControl_New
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
            this.tableLayoutPanelAll = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnResultData = new System.Windows.Forms.Label();
            this.btnContactData = new System.Windows.Forms.Label();
            this.timerCheck_btnSearchData_Pressed = new System.Windows.Forms.Timer(this.components);
            this.timerCheck_btnFileLoad_Pressed = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanelAll.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanelAll
            // 
            this.tableLayoutPanelAll.ColumnCount = 1;
            this.tableLayoutPanelAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelAll.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanelAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelAll.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelAll.Name = "tableLayoutPanelAll";
            this.tableLayoutPanelAll.RowCount = 2;
            this.tableLayoutPanelAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 4.666667F));
            this.tableLayoutPanelAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 95.33334F));
            this.tableLayoutPanelAll.Size = new System.Drawing.Size(1400, 600);
            this.tableLayoutPanelAll.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 8;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333334F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333334F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333334F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333334F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333334F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333334F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.btnResultData, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnContactData, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1394, 21);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnResultData
            // 
            this.btnResultData.AutoSize = true;
            this.btnResultData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResultData.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnResultData.Location = new System.Drawing.Point(3, 0);
            this.btnResultData.Name = "btnResultData";
            this.btnResultData.Size = new System.Drawing.Size(110, 21);
            this.btnResultData.TabIndex = 5;
            this.btnResultData.Text = "Result Data";
            this.btnResultData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnResultData.Click += new System.EventHandler(this.btnResultData_Click);
            // 
            // btnContactData
            // 
            this.btnContactData.AutoSize = true;
            this.btnContactData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnContactData.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnContactData.Location = new System.Drawing.Point(119, 0);
            this.btnContactData.Name = "btnContactData";
            this.btnContactData.Size = new System.Drawing.Size(110, 21);
            this.btnContactData.TabIndex = 6;
            this.btnContactData.Text = "Contact Data";
            this.btnContactData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnContactData.Visible = false;
            this.btnContactData.Click += new System.EventHandler(this.btnContactData_Click);
            // 
            // timerCheck_btnSearchData_Pressed
            // 
            this.timerCheck_btnSearchData_Pressed.Tick += new System.EventHandler(this.timerCheck_btnSearchData_Pressed_Tick);
            // 
            // timerCheck_btnFileLoad_Pressed
            // 
            this.timerCheck_btnFileLoad_Pressed.Tick += new System.EventHandler(this.timerCheck_btnLoadData_Pressed_Tick);
            // 
            // DataViewControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanelAll);
            this.Name = "DataViewControl_New";
            this.Size = new System.Drawing.Size(1400, 600);
            this.Load += new System.EventHandler(this.DataViewControl_New_Load);
            this.tableLayoutPanelAll.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelAll;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Timer timerCheck_btnSearchData_Pressed;
        private System.Windows.Forms.Timer timerCheck_btnFileLoad_Pressed;
        private System.Windows.Forms.Label btnResultData;
        private System.Windows.Forms.Label btnContactData;
    }
}
