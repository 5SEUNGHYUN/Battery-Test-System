
namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    partial class AmbientFanControl_New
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.label25 = new System.Windows.Forms.Label();
            this.dgvAFanControl = new System.Windows.Forms.DataGridView();
            this.dgvAFanColumn0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAFanColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAFanColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbAFanControlList = new System.Windows.Forms.ComboBox();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAFanControl)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.label25, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.dgvAFanControl, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.cbAFanControlList, 1, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 2;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(278, 269);
            this.tableLayoutPanel5.TabIndex = 2;
            // 
            // label25
            // 
            this.label25.BackColor = System.Drawing.Color.White;
            this.label25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label25.Location = new System.Drawing.Point(4, 4);
            this.label25.Margin = new System.Windows.Forms.Padding(4);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(131, 22);
            this.label25.TabIndex = 37;
            this.label25.Text = "Control List Count";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgvAFanControl
            // 
            this.dgvAFanControl.AllowUserToAddRows = false;
            this.dgvAFanControl.AllowUserToDeleteRows = false;
            this.dgvAFanControl.AllowUserToResizeColumns = false;
            this.dgvAFanControl.AllowUserToResizeRows = false;
            this.dgvAFanControl.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAFanControl.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAFanControl.ColumnHeadersHeight = 29;
            this.dgvAFanControl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAFanControl.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvAFanColumn0,
            this.dgvAFanColumn1,
            this.dgvAFanColumn2});
            this.tableLayoutPanel5.SetColumnSpan(this.dgvAFanControl, 2);
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAFanControl.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvAFanControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAFanControl.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvAFanControl.Location = new System.Drawing.Point(3, 33);
            this.dgvAFanControl.MultiSelect = false;
            this.dgvAFanControl.Name = "dgvAFanControl";
            this.dgvAFanControl.RowHeadersVisible = false;
            this.dgvAFanControl.RowHeadersWidth = 51;
            this.dgvAFanControl.RowTemplate.Height = 27;
            this.dgvAFanControl.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvAFanControl.Size = new System.Drawing.Size(272, 233);
            this.dgvAFanControl.TabIndex = 34;
            // 
            // dgvAFanColumn0
            // 
            this.dgvAFanColumn0.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dgvAFanColumn0.FillWeight = 50F;
            this.dgvAFanColumn0.HeaderText = "No";
            this.dgvAFanColumn0.MinimumWidth = 6;
            this.dgvAFanColumn0.Name = "dgvAFanColumn0";
            this.dgvAFanColumn0.ReadOnly = true;
            this.dgvAFanColumn0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvAFanColumn0.Width = 32;
            // 
            // dgvAFanColumn1
            // 
            this.dgvAFanColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAFanColumn1.FillWeight = 74.11765F;
            this.dgvAFanColumn1.HeaderText = "Fan Speed(%)";
            this.dgvAFanColumn1.MinimumWidth = 6;
            this.dgvAFanColumn1.Name = "dgvAFanColumn1";
            this.dgvAFanColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvAFanColumn2
            // 
            this.dgvAFanColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvAFanColumn2.FillWeight = 105.8824F;
            this.dgvAFanColumn2.HeaderText = "Upper Temperature(℃)";
            this.dgvAFanColumn2.MinimumWidth = 8;
            this.dgvAFanColumn2.Name = "dgvAFanColumn2";
            this.dgvAFanColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // cbAFanControlList
            // 
            this.cbAFanControlList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbAFanControlList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAFanControlList.DropDownWidth = 153;
            this.cbAFanControlList.FormattingEnabled = true;
            this.cbAFanControlList.ItemHeight = 12;
            this.cbAFanControlList.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "Smart Temperature Control"});
            this.cbAFanControlList.Location = new System.Drawing.Point(143, 4);
            this.cbAFanControlList.Margin = new System.Windows.Forms.Padding(4);
            this.cbAFanControlList.Name = "cbAFanControlList";
            this.cbAFanControlList.Size = new System.Drawing.Size(131, 20);
            this.cbAFanControlList.TabIndex = 44;
            this.cbAFanControlList.SelectedIndexChanged += new System.EventHandler(this.cbAFanControlList_SelectedIndexChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.dataGridViewTextBoxColumn1.FillWeight = 50F;
            this.dataGridViewTextBoxColumn1.HeaderText = "No";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.FillWeight = 74.11765F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Fan Speed(%)";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.FillWeight = 105.8824F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Upper Temperature(℃)";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // AmbientFanControl_New
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.Controls.Add(this.tableLayoutPanel5);
            this.Name = "AmbientFanControl_New";
            this.Size = new System.Drawing.Size(278, 269);
            this.tableLayoutPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAFanControl)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAFanColumn0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAFanColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAFanColumn2;
        private System.Windows.Forms.DataGridView dgvAFanControl;
        private System.Windows.Forms.ComboBox cbAFanControlList;
    }
}
