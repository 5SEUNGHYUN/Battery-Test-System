
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class WaterCoolingControl_New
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.tableLayoutPanel13 = new System.Windows.Forms.TableLayoutPanel();
            this.btnWcManualSet = new BCCustomControls.BCControls.BCButton();
            this.label3 = new System.Windows.Forms.Label();
            this.tbWcManualSet = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel17 = new System.Windows.Forms.TableLayoutPanel();
            this.label11 = new System.Windows.Forms.Label();
            this.btnWaterCoolingAllApply = new BCCustomControls.BCControls.BCButton();
            this.dgvWCControl = new System.Windows.Forms.DataGridView();
            this.dgvWCAControl0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvWCAControl1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbWCAControlList = new System.Windows.Forms.ComboBox();
            this.btnWaterCoolingApply = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.btbWcAutoEnable = new BCCustomControls.BCControls.BCToggleButton();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel13.SuspendLayout();
            this.tableLayoutPanel17.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWCControl)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.groupBox1.Size = new System.Drawing.Size(400, 580);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.Controls.Add(this.tableLayoutPanel2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(4, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(392, 559);
            this.panel2.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel13, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel17, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(392, 559);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // label5
            // 
            this.tableLayoutPanel2.SetColumnSpan(this.label5, 4);
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(4, 70);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 6, 4, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(384, 24);
            this.label5.TabIndex = 49;
            this.label5.Text = "Water cooling settings for each temperature";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // tableLayoutPanel13
            // 
            this.tableLayoutPanel13.ColumnCount = 3;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel13, 4);
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.62F));
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.62F));
            this.tableLayoutPanel13.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.76F));
            this.tableLayoutPanel13.Controls.Add(this.btnWcManualSet, 2, 0);
            this.tableLayoutPanel13.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel13.Controls.Add(this.tbWcManualSet, 1, 0);
            this.tableLayoutPanel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel13.Location = new System.Drawing.Point(0, 32);
            this.tableLayoutPanel13.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel13.Name = "tableLayoutPanel13";
            this.tableLayoutPanel13.RowCount = 1;
            this.tableLayoutPanel13.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel13.Size = new System.Drawing.Size(392, 32);
            this.tableLayoutPanel13.TabIndex = 48;
            // 
            // btnWcManualSet
            // 
            this.btnWcManualSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnWcManualSet.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnWcManualSet.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnWcManualSet.BorderRadius = 5;
            this.btnWcManualSet.BorderSize = 0;
            this.btnWcManualSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWcManualSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWcManualSet.FbOffColor = System.Drawing.Color.Silver;
            this.btnWcManualSet.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnWcManualSet.FlatAppearance.BorderSize = 0;
            this.btnWcManualSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWcManualSet.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWcManualSet.ForeColor = System.Drawing.Color.White;
            this.btnWcManualSet.Location = new System.Drawing.Point(306, 4);
            this.btnWcManualSet.Margin = new System.Windows.Forms.Padding(4);
            this.btnWcManualSet.Name = "btnWcManualSet";
            this.btnWcManualSet.Size = new System.Drawing.Size(82, 24);
            this.btnWcManualSet.TabIndex = 50;
            this.btnWcManualSet.Text = "Set";
            this.btnWcManualSet.TextColor = System.Drawing.Color.White;
            this.btnWcManualSet.UseVisualStyleBackColor = false;
            this.btnWcManualSet.Click += new System.EventHandler(this.btnWcManualSet_Click);
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(4, 4);
            this.label3.Margin = new System.Windows.Forms.Padding(4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 24);
            this.label3.TabIndex = 21;
            this.label3.Text = "Manual Value";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tbWcManualSet
            // 
            this.tbWcManualSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbWcManualSet.Location = new System.Drawing.Point(154, 3);
            this.tbWcManualSet.Name = "tbWcManualSet";
            this.tbWcManualSet.Size = new System.Drawing.Size(145, 24);
            this.tbWcManualSet.TabIndex = 51;
            this.tbWcManualSet.Text = "0";
            // 
            // tableLayoutPanel17
            // 
            this.tableLayoutPanel17.ColumnCount = 2;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel17, 4);
            this.tableLayoutPanel17.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel17.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel17.Controls.Add(this.label11, 0, 0);
            this.tableLayoutPanel17.Controls.Add(this.btnWaterCoolingAllApply, 0, 3);
            this.tableLayoutPanel17.Controls.Add(this.dgvWCControl, 0, 1);
            this.tableLayoutPanel17.Controls.Add(this.cbWCAControlList, 1, 0);
            this.tableLayoutPanel17.Controls.Add(this.btnWaterCoolingApply, 0, 2);
            this.tableLayoutPanel17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel17.Location = new System.Drawing.Point(0, 96);
            this.tableLayoutPanel17.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel17.Name = "tableLayoutPanel17";
            this.tableLayoutPanel17.RowCount = 4;
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel17.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel17.Size = new System.Drawing.Size(392, 463);
            this.tableLayoutPanel17.TabIndex = 0;
            // 
            // label11
            // 
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(4, 4);
            this.label11.Margin = new System.Windows.Forms.Padding(4);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(188, 24);
            this.label11.TabIndex = 37;
            this.label11.Text = "Control List Count";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnWaterCoolingAllApply
            // 
            this.btnWaterCoolingAllApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnWaterCoolingAllApply.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnWaterCoolingAllApply.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnWaterCoolingAllApply.BorderRadius = 5;
            this.btnWaterCoolingAllApply.BorderSize = 0;
            this.tableLayoutPanel17.SetColumnSpan(this.btnWaterCoolingAllApply, 2);
            this.btnWaterCoolingAllApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWaterCoolingAllApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWaterCoolingAllApply.FbOffColor = System.Drawing.Color.Silver;
            this.btnWaterCoolingAllApply.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnWaterCoolingAllApply.FlatAppearance.BorderSize = 0;
            this.btnWaterCoolingAllApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWaterCoolingAllApply.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWaterCoolingAllApply.ForeColor = System.Drawing.Color.White;
            this.btnWaterCoolingAllApply.Location = new System.Drawing.Point(3, 433);
            this.btnWaterCoolingAllApply.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.btnWaterCoolingAllApply.Name = "btnWaterCoolingAllApply";
            this.btnWaterCoolingAllApply.Size = new System.Drawing.Size(386, 27);
            this.btnWaterCoolingAllApply.TabIndex = 36;
            this.btnWaterCoolingAllApply.Text = "Apply all Stages";
            this.btnWaterCoolingAllApply.TextColor = System.Drawing.Color.White;
            this.btnWaterCoolingAllApply.UseVisualStyleBackColor = false;
            this.btnWaterCoolingAllApply.Click += new System.EventHandler(this.btnWaterCoolingApply_Click);
            // 
            // dgvWCControl
            // 
            this.dgvWCControl.AllowUserToAddRows = false;
            this.dgvWCControl.AllowUserToDeleteRows = false;
            this.dgvWCControl.AllowUserToResizeColumns = false;
            this.dgvWCControl.AllowUserToResizeRows = false;
            this.dgvWCControl.BackgroundColor = System.Drawing.Color.White;
            this.dgvWCControl.ColumnHeadersHeight = 29;
            this.dgvWCControl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvWCControl.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvWCAControl0,
            this.dgvWCAControl1});
            this.tableLayoutPanel17.SetColumnSpan(this.dgvWCControl, 2);
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWCControl.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvWCControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWCControl.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvWCControl.Location = new System.Drawing.Point(3, 35);
            this.dgvWCControl.MultiSelect = false;
            this.dgvWCControl.Name = "dgvWCControl";
            this.dgvWCControl.RowHeadersVisible = false;
            this.dgvWCControl.RowHeadersWidth = 51;
            this.dgvWCControl.RowTemplate.Height = 27;
            this.dgvWCControl.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvWCControl.Size = new System.Drawing.Size(386, 365);
            this.dgvWCControl.TabIndex = 34;
            // 
            // dgvWCAControl0
            // 
            this.dgvWCAControl0.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvWCAControl0.FillWeight = 63.9594F;
            this.dgvWCAControl0.HeaderText = "Valve(%)";
            this.dgvWCAControl0.MinimumWidth = 6;
            this.dgvWCAControl0.Name = "dgvWCAControl0";
            this.dgvWCAControl0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvWCAControl1
            // 
            this.dgvWCAControl1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvWCAControl1.FillWeight = 116.0406F;
            this.dgvWCAControl1.HeaderText = "Upper Temperature(℃)";
            this.dgvWCAControl1.MinimumWidth = 8;
            this.dgvWCAControl1.Name = "dgvWCAControl1";
            this.dgvWCAControl1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // cbWCAControlList
            // 
            this.cbWCAControlList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbWCAControlList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWCAControlList.FormattingEnabled = true;
            this.cbWCAControlList.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.cbWCAControlList.Location = new System.Drawing.Point(200, 4);
            this.cbWCAControlList.Margin = new System.Windows.Forms.Padding(4);
            this.cbWCAControlList.Name = "cbWCAControlList";
            this.cbWCAControlList.Size = new System.Drawing.Size(188, 25);
            this.cbWCAControlList.TabIndex = 44;
            this.cbWCAControlList.SelectedIndexChanged += new System.EventHandler(this.cbWCAControlList_SelectedIndexChanged);
            // 
            // btnWaterCoolingApply
            // 
            this.btnWaterCoolingApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnWaterCoolingApply.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnWaterCoolingApply.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnWaterCoolingApply.BorderRadius = 5;
            this.btnWaterCoolingApply.BorderSize = 0;
            this.tableLayoutPanel17.SetColumnSpan(this.btnWaterCoolingApply, 2);
            this.btnWaterCoolingApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWaterCoolingApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWaterCoolingApply.FbOffColor = System.Drawing.Color.Silver;
            this.btnWaterCoolingApply.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnWaterCoolingApply.FlatAppearance.BorderSize = 0;
            this.btnWaterCoolingApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWaterCoolingApply.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWaterCoolingApply.ForeColor = System.Drawing.Color.White;
            this.btnWaterCoolingApply.Location = new System.Drawing.Point(3, 403);
            this.btnWaterCoolingApply.Margin = new System.Windows.Forms.Padding(3, 0, 3, 3);
            this.btnWaterCoolingApply.Name = "btnWaterCoolingApply";
            this.btnWaterCoolingApply.Size = new System.Drawing.Size(386, 27);
            this.btnWaterCoolingApply.TabIndex = 35;
            this.btnWaterCoolingApply.Text = "Apply selected Stage";
            this.btnWaterCoolingApply.TextColor = System.Drawing.Color.White;
            this.btnWaterCoolingApply.UseVisualStyleBackColor = false;
            this.btnWaterCoolingApply.Click += new System.EventHandler(this.btnWaterCoolingApply_Click);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel2.SetColumnSpan(this.tableLayoutPanel4, 4);
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.23577F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.76423F));
            this.tableLayoutPanel4.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.btbWcAutoEnable, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(392, 32);
            this.tableLayoutPanel4.TabIndex = 47;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(4, 4);
            this.label4.Margin = new System.Windows.Forms.Padding(4);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(294, 24);
            this.label4.TabIndex = 21;
            this.label4.Text = "Auto Enable";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btbWcAutoEnable
            // 
            this.btbWcAutoEnable.BackColor = System.Drawing.Color.Transparent;
            this.btbWcAutoEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btbWcAutoEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btbWcAutoEnable.FbOffColor = System.Drawing.Color.Silver;
            this.btbWcAutoEnable.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btbWcAutoEnable.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btbWcAutoEnable.Location = new System.Drawing.Point(306, 4);
            this.btbWcAutoEnable.Margin = new System.Windows.Forms.Padding(4);
            this.btbWcAutoEnable.MinimumSize = new System.Drawing.Size(56, 26);
            this.btbWcAutoEnable.Name = "btbWcAutoEnable";
            this.btbWcAutoEnable.OffBackColor = System.Drawing.Color.Gray;
            this.btbWcAutoEnable.OffText = "Off";
            this.btbWcAutoEnable.OffToggleColor = System.Drawing.Color.Gainsboro;
            this.btbWcAutoEnable.OnBackColor = System.Drawing.Color.MediumTurquoise;
            this.btbWcAutoEnable.OnText = "On";
            this.btbWcAutoEnable.OnToggleColor = System.Drawing.Color.WhiteSmoke;
            this.btbWcAutoEnable.Size = new System.Drawing.Size(82, 26);
            this.btbWcAutoEnable.TabIndex = 23;
            this.btbWcAutoEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btbWcAutoEnable.ThinButton = false;
            this.btbWcAutoEnable.UseRound = true;
            this.btbWcAutoEnable.UseText = false;
            this.btbWcAutoEnable.UseVisualStyleBackColor = false;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn1.FillWeight = 63.9594F;
            this.dataGridViewTextBoxColumn1.HeaderText = "Valve(%)";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.FillWeight = 116.0406F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Upper Temperature(℃)";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // WaterCoolingControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox1);
            this.Name = "WaterCoolingControl_New";
            this.Size = new System.Drawing.Size(400, 580);
            this.Load += new System.EventHandler(this.WaterCoolingControl_New_Load);
            this.groupBox1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel13.ResumeLayout(false);
            this.tableLayoutPanel13.PerformLayout();
            this.tableLayoutPanel17.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWCControl)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel13;
        private BCCustomControls.BCControls.BCButton btnWcManualSet;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbWcManualSet;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel17;
        private System.Windows.Forms.Label label11;
        private BCCustomControls.BCControls.BCButton btnWaterCoolingAllApply;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWCAControl0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvWCAControl1;
        private BCCustomControls.BCControls.BCButton btnWaterCoolingApply;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label4;
        private BCCustomControls.BCControls.BCToggleButton btbWcAutoEnable;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        public System.Windows.Forms.DataGridView dgvWCControl;
        public System.Windows.Forms.ComboBox cbWCAControlList;
    }
}
