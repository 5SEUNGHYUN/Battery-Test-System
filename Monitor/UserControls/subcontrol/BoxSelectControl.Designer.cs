
namespace Monitor.UserControls.subcontrol
{
    partial class BoxSelectControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BoxSelectControl));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.bcButton2 = new BCCustomControls.BCControls.BCButton();
            this.imgMaint = new System.Windows.Forms.ImageList(this.components);
            this.bcButton1 = new BCCustomControls.BCControls.BCButton();
            this.btnBoxSearch = new BCCustomControls.BCControls.BCButton();
            this.cbLevel = new BCCustomControls.BCControls.BCComboBox();
            this.cbTower = new BCCustomControls.BCControls.BCComboBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFBS = new BCCustomControls.BCControls.BCLabel();
            this.lblBoxNo = new BCCustomControls.BCControls.BCLabel();
            this.SetBayFloorTimer = new System.Windows.Forms.Timer(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tableLayoutPanel1.Controls.Add(this.bcButton2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.bcButton1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnBoxSearch, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.cbLevel, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.cbTower, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(219, 104);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // bcButton2
            // 
            this.bcButton2.BackColor = System.Drawing.Color.Transparent;
            this.bcButton2.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcButton2.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcButton2.BorderRadius = 0;
            this.bcButton2.BorderSize = 0;
            this.bcButton2.Cursor = System.Windows.Forms.Cursors.Default;
            this.bcButton2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcButton2.FbOffColor = System.Drawing.Color.Silver;
            this.bcButton2.FbOnColor = System.Drawing.Color.LimeGreen;
            this.bcButton2.FlatAppearance.BorderSize = 0;
            this.bcButton2.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.bcButton2.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.bcButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcButton2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcButton2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.bcButton2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcButton2.ImageIndex = 0;
            this.bcButton2.ImageList = this.imgMaint;
            this.bcButton2.Location = new System.Drawing.Point(1, 35);
            this.bcButton2.Margin = new System.Windows.Forms.Padding(1);
            this.bcButton2.Name = "bcButton2";
            this.bcButton2.Size = new System.Drawing.Size(81, 32);
            this.bcButton2.TabIndex = 6;
            this.bcButton2.Text = "Tower";
            this.bcButton2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcButton2.TextColor = System.Drawing.SystemColors.ControlText;
            this.bcButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.bcButton2.UseVisualStyleBackColor = false;
            // 
            // imgMaint
            // 
            this.imgMaint.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgMaint.ImageStream")));
            this.imgMaint.TransparentColor = System.Drawing.Color.Transparent;
            this.imgMaint.Images.SetKeyName(0, "tower.png");
            this.imgMaint.Images.SetKeyName(1, "level.png");
            // 
            // bcButton1
            // 
            this.bcButton1.BackColor = System.Drawing.Color.Transparent;
            this.bcButton1.BackgroundColor = System.Drawing.Color.Transparent;
            this.bcButton1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.bcButton1.BorderRadius = 0;
            this.bcButton1.BorderSize = 0;
            this.bcButton1.Cursor = System.Windows.Forms.Cursors.Default;
            this.bcButton1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bcButton1.FbOffColor = System.Drawing.Color.Silver;
            this.bcButton1.FbOnColor = System.Drawing.Color.LimeGreen;
            this.bcButton1.FlatAppearance.BorderSize = 0;
            this.bcButton1.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.bcButton1.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.bcButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bcButton1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bcButton1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.bcButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcButton1.ImageIndex = 1;
            this.bcButton1.ImageList = this.imgMaint;
            this.bcButton1.Location = new System.Drawing.Point(84, 35);
            this.bcButton1.Margin = new System.Windows.Forms.Padding(1);
            this.bcButton1.Name = "bcButton1";
            this.bcButton1.Size = new System.Drawing.Size(81, 32);
            this.bcButton1.TabIndex = 7;
            this.bcButton1.Text = " Level";
            this.bcButton1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bcButton1.TextColor = System.Drawing.SystemColors.ControlText;
            this.bcButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.bcButton1.UseVisualStyleBackColor = false;
            // 
            // btnBoxSearch
            // 
            this.btnBoxSearch.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnBoxSearch.BackgroundColor = System.Drawing.Color.LightSeaGreen;
            this.btnBoxSearch.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnBoxSearch.BorderRadius = 20;
            this.btnBoxSearch.BorderSize = 0;
            this.btnBoxSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBoxSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBoxSearch.FbOffColor = System.Drawing.Color.Silver;
            this.btnBoxSearch.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnBoxSearch.FlatAppearance.BorderSize = 0;
            this.btnBoxSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBoxSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoxSearch.ForeColor = System.Drawing.Color.White;
            this.btnBoxSearch.Image = ((System.Drawing.Image)(resources.GetObject("btnBoxSearch.Image")));
            this.btnBoxSearch.Location = new System.Drawing.Point(169, 37);
            this.btnBoxSearch.Name = "btnBoxSearch";
            this.tableLayoutPanel1.SetRowSpan(this.btnBoxSearch, 2);
            this.btnBoxSearch.Size = new System.Drawing.Size(47, 64);
            this.btnBoxSearch.TabIndex = 10;
            this.btnBoxSearch.TextColor = System.Drawing.Color.White;
            this.btnBoxSearch.UseVisualStyleBackColor = false;
            this.btnBoxSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cbLevel
            // 
            this.cbLevel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbLevel.BorderColor = System.Drawing.Color.LightSeaGreen;
            this.cbLevel.BorderSize = 1;
            this.cbLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLevel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLevel.ForeColor = System.Drawing.Color.DimGray;
            this.cbLevel.IconColor = System.Drawing.Color.LightSeaGreen;
            this.cbLevel.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cbLevel.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(228)))), ((int)(((byte)(245)))));
            this.cbLevel.ListTextColor = System.Drawing.Color.DimGray;
            this.cbLevel.Location = new System.Drawing.Point(86, 71);
            this.cbLevel.MinimumSize = new System.Drawing.Size(50, 20);
            this.cbLevel.Name = "cbLevel";
            this.cbLevel.Padding = new System.Windows.Forms.Padding(1);
            this.cbLevel.Size = new System.Drawing.Size(77, 30);
            this.cbLevel.TabIndex = 9;
            this.cbLevel.Texts = "";
            // 
            // cbTower
            // 
            this.cbTower.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cbTower.BorderColor = System.Drawing.Color.LightSeaGreen;
            this.cbTower.BorderSize = 1;
            this.cbTower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbTower.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTower.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTower.ForeColor = System.Drawing.Color.DimGray;
            this.cbTower.IconColor = System.Drawing.Color.LightSeaGreen;
            this.cbTower.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13"});
            this.cbTower.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(228)))), ((int)(((byte)(245)))));
            this.cbTower.ListTextColor = System.Drawing.Color.DimGray;
            this.cbTower.Location = new System.Drawing.Point(3, 71);
            this.cbTower.MinimumSize = new System.Drawing.Size(50, 20);
            this.cbTower.Name = "cbTower";
            this.cbTower.Padding = new System.Windows.Forms.Padding(1);
            this.cbTower.Size = new System.Drawing.Size(77, 30);
            this.cbTower.TabIndex = 8;
            this.cbTower.Texts = "";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 3);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.14754F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.85246F));
            this.tableLayoutPanel2.Controls.Add(this.lblFBS, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblBoxNo, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(219, 34);
            this.tableLayoutPanel2.TabIndex = 13;
            // 
            // lblFBS
            // 
            this.lblFBS.BackColor = System.Drawing.Color.Transparent;
            this.lblFBS.BackgroundColor = System.Drawing.Color.Transparent;
            this.lblFBS.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.lblFBS.BorderRadius = 9;
            this.lblFBS.BorderSize = 0;
            this.lblFBS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFBS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFBS.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFBS.ForeColor = System.Drawing.Color.Black;
            this.lblFBS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFBS.Location = new System.Drawing.Point(71, 3);
            this.lblFBS.Margin = new System.Windows.Forms.Padding(3);
            this.lblFBS.Name = "lblFBS";
            this.lblFBS.Size = new System.Drawing.Size(145, 28);
            this.lblFBS.TabIndex = 12;
            this.lblFBS.Text = "FBS";
            this.lblFBS.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblFBS.TextColor = System.Drawing.Color.Black;
            this.lblFBS.Visible = false;
            // 
            // lblBoxNo
            // 
            this.lblBoxNo.BackColor = System.Drawing.Color.Transparent;
            this.lblBoxNo.BackgroundColor = System.Drawing.Color.Transparent;
            this.lblBoxNo.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.lblBoxNo.BorderRadius = 2;
            this.lblBoxNo.BorderSize = 0;
            this.lblBoxNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBoxNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblBoxNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBoxNo.ForeColor = System.Drawing.Color.Black;
            this.lblBoxNo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBoxNo.Location = new System.Drawing.Point(3, 3);
            this.lblBoxNo.Margin = new System.Windows.Forms.Padding(3);
            this.lblBoxNo.Name = "lblBoxNo";
            this.lblBoxNo.Size = new System.Drawing.Size(62, 28);
            this.lblBoxNo.TabIndex = 11;
            this.lblBoxNo.Text = "1 - 1";
            this.lblBoxNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBoxNo.TextColor = System.Drawing.Color.Black;
            // 
            // SetBayFloorTimer
            // 
            this.SetBayFloorTimer.Interval = 1000;
            this.SetBayFloorTimer.Tick += new System.EventHandler(this.SetBayFloorTimer_Tick);
            // 
            // BoxSelectControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "BoxSelectControl";
            this.Size = new System.Drawing.Size(219, 104);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private BCCustomControls.BCControls.BCButton bcButton2;
        private BCCustomControls.BCControls.BCButton bcButton1;
        private System.Windows.Forms.ImageList imgMaint;
        public BCCustomControls.BCControls.BCButton btnBoxSearch;
        public BCCustomControls.BCControls.BCComboBox cbTower;
        public BCCustomControls.BCControls.BCComboBox cbLevel;
        public BCCustomControls.BCControls.BCLabel lblFBS;
        private System.Windows.Forms.Timer SetBayFloorTimer;
        private BCCustomControls.BCControls.BCLabel lblBoxNo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}
