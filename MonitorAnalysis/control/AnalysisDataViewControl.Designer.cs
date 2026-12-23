
using System.Drawing;
using ScottPlot;
using ScottPlot.WinForms;

namespace MonitorAnalysis.control
{
    partial class AnalysisDataViewControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.cbNetworkDriveEnable = new BCCustomControls.BCControls.BCRadioButton();
            this.cbLocalBinUse = new BCCustomControls.BCControls.BCRadioButton();
            this.cbLocalCsvUse = new BCCustomControls.BCControls.BCRadioButton();
            this.btnDataFileLoad = new BCCustomControls.BCControls.BCButton();
            this.tableLayoutPanelPlotGraph = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelDgv = new System.Windows.Forms.TableLayoutPanel();
            this.dgvAnalysis = new System.Windows.Forms.DataGridView();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.cbDataType = new System.Windows.Forms.ComboBox();
            this.cbChannel = new System.Windows.Forms.ComboBox();
            this.btnLeft = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFileDate = new System.Windows.Forms.Label();
            this.btnChannelSet = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTimeInterval = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanelPlotGraph.SuspendLayout();
            this.tableLayoutPanelDgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnalysis)).BeginInit();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.80263F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 85.19736F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel5, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanelPlotGraph, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1514, 913);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Controls.Add(this.groupBox2, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 2;
            this.tableLayoutPanel1.SetRowSpan(this.tableLayoutPanel5, 2);
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 152F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(220, 909);
            this.tableLayoutPanel5.TabIndex = 5;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.treeView1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(2, 154);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(216, 753);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chart";
            // 
            // treeView1
            // 
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Location = new System.Drawing.Point(2, 22);
            this.treeView1.Margin = new System.Windows.Forms.Padding(2);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(212, 729);
            this.treeView1.TabIndex = 7;
            this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterCheck);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.cbNetworkDriveEnable, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.cbLocalBinUse, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.cbLocalCsvUse, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.btnDataFileLoad, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(214, 146);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // cbNetworkDriveEnable
            // 
            this.cbNetworkDriveEnable.AutoSize = true;
            this.cbNetworkDriveEnable.Checked = true;
            this.cbNetworkDriveEnable.CheckedColor = System.Drawing.Color.MediumTurquoise;
            this.cbNetworkDriveEnable.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbNetworkDriveEnable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbNetworkDriveEnable.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.cbNetworkDriveEnable.Location = new System.Drawing.Point(3, 59);
            this.cbNetworkDriveEnable.MinimumSize = new System.Drawing.Size(0, 21);
            this.cbNetworkDriveEnable.Name = "cbNetworkDriveEnable";
            this.cbNetworkDriveEnable.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.cbNetworkDriveEnable.Size = new System.Drawing.Size(208, 24);
            this.cbNetworkDriveEnable.TabIndex = 2;
            this.cbNetworkDriveEnable.TabStop = true;
            this.cbNetworkDriveEnable.Text = "SBC(.DAT)";
            this.cbNetworkDriveEnable.UnCheckedColor = System.Drawing.Color.Gray;
            this.cbNetworkDriveEnable.UseVisualStyleBackColor = true;
            this.cbNetworkDriveEnable.Visible = false;
            // 
            // cbLocalBinUse
            // 
            this.cbLocalBinUse.AutoSize = true;
            this.cbLocalBinUse.Checked = true;
            this.cbLocalBinUse.CheckedColor = System.Drawing.Color.MediumTurquoise;
            this.cbLocalBinUse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbLocalBinUse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbLocalBinUse.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.cbLocalBinUse.Location = new System.Drawing.Point(3, 89);
            this.cbLocalBinUse.MinimumSize = new System.Drawing.Size(0, 21);
            this.cbLocalBinUse.Name = "cbLocalBinUse";
            this.cbLocalBinUse.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.cbLocalBinUse.Size = new System.Drawing.Size(208, 24);
            this.cbLocalBinUse.TabIndex = 2;
            this.cbLocalBinUse.TabStop = true;
            this.cbLocalBinUse.Text = "PC(.DAT)";
            this.cbLocalBinUse.UnCheckedColor = System.Drawing.Color.Gray;
            this.cbLocalBinUse.UseVisualStyleBackColor = true;
            // 
            // cbLocalCsvUse
            // 
            this.cbLocalCsvUse.AutoSize = true;
            this.cbLocalCsvUse.CheckedColor = System.Drawing.Color.MediumTurquoise;
            this.cbLocalCsvUse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbLocalCsvUse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbLocalCsvUse.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.cbLocalCsvUse.Location = new System.Drawing.Point(3, 119);
            this.cbLocalCsvUse.MinimumSize = new System.Drawing.Size(0, 21);
            this.cbLocalCsvUse.Name = "cbLocalCsvUse";
            this.cbLocalCsvUse.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.cbLocalCsvUse.Size = new System.Drawing.Size(208, 24);
            this.cbLocalCsvUse.TabIndex = 2;
            this.cbLocalCsvUse.Text = "PC(.CSV)";
            this.cbLocalCsvUse.UnCheckedColor = System.Drawing.Color.Gray;
            this.cbLocalCsvUse.UseVisualStyleBackColor = true;
            // 
            // btnDataFileLoad
            // 
            this.btnDataFileLoad.BackColor = System.Drawing.Color.DarkTurquoise;
            this.btnDataFileLoad.BackgroundColor = System.Drawing.Color.DarkTurquoise;
            this.btnDataFileLoad.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnDataFileLoad.BorderRadius = 40;
            this.btnDataFileLoad.BorderSize = 0;
            this.btnDataFileLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDataFileLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDataFileLoad.FbOffColor = System.Drawing.Color.Silver;
            this.btnDataFileLoad.FbOnColor = System.Drawing.Color.LimeGreen;
            this.btnDataFileLoad.FlatAppearance.BorderSize = 0;
            this.btnDataFileLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDataFileLoad.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnDataFileLoad.ForeColor = System.Drawing.Color.White;
            this.btnDataFileLoad.Location = new System.Drawing.Point(3, 3);
            this.btnDataFileLoad.Name = "btnDataFileLoad";
            this.btnDataFileLoad.Size = new System.Drawing.Size(208, 50);
            this.btnDataFileLoad.TabIndex = 3;
            this.btnDataFileLoad.Text = "Load file";
            this.btnDataFileLoad.TextColor = System.Drawing.Color.White;
            this.btnDataFileLoad.UseVisualStyleBackColor = false;
            this.btnDataFileLoad.Click += new System.EventHandler(this.btnDataFileLoad_Click);
            // 
            // tableLayoutPanelPlotGraph
            // 
            this.tableLayoutPanelPlotGraph.ColumnCount = 1;
            this.tableLayoutPanelPlotGraph.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelPlotGraph.Controls.Add(this.tableLayoutPanelDgv, 0, 1);
            this.tableLayoutPanelPlotGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelPlotGraph.Location = new System.Drawing.Point(226, 34);
            this.tableLayoutPanelPlotGraph.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanelPlotGraph.Name = "tableLayoutPanelPlotGraph";
            this.tableLayoutPanelPlotGraph.RowCount = 2;
            this.tableLayoutPanelPlotGraph.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 73.66019F));
            this.tableLayoutPanelPlotGraph.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 26.33979F));
            this.tableLayoutPanelPlotGraph.Size = new System.Drawing.Size(1286, 877);
            this.tableLayoutPanelPlotGraph.TabIndex = 10;
            // 
            // tableLayoutPanelDgv
            // 
            this.tableLayoutPanelDgv.ColumnCount = 2;
            this.tableLayoutPanelDgv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.72189F));
            this.tableLayoutPanelDgv.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.27812F));
            this.tableLayoutPanelDgv.Controls.Add(this.dgvAnalysis, 0, 0);
            this.tableLayoutPanelDgv.Controls.Add(this.tableLayoutPanel3, 1, 0);
            this.tableLayoutPanelDgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelDgv.Location = new System.Drawing.Point(3, 648);
            this.tableLayoutPanelDgv.Name = "tableLayoutPanelDgv";
            this.tableLayoutPanelDgv.RowCount = 1;
            this.tableLayoutPanelDgv.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelDgv.Size = new System.Drawing.Size(1280, 226);
            this.tableLayoutPanelDgv.TabIndex = 10;
            // 
            // dgvAnalysis
            // 
            this.dgvAnalysis.AllowUserToAddRows = false;
            this.dgvAnalysis.AllowUserToDeleteRows = false;
            this.dgvAnalysis.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAnalysis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAnalysis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAnalysis.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column6,
            this.Column5,
            this.dd,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column7,
            this.Column8});
            this.dgvAnalysis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAnalysis.Location = new System.Drawing.Point(3, 3);
            this.dgvAnalysis.Name = "dgvAnalysis";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAnalysis.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAnalysis.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvAnalysis.RowTemplate.Height = 23;
            this.dgvAnalysis.Size = new System.Drawing.Size(976, 220);
            this.dgvAnalysis.TabIndex = 10;
            // 
            // Column6
            // 
            this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column6.HeaderText = "-4";
            this.Column6.Name = "Column6";
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column5.HeaderText = "-3";
            this.Column5.Name = "Column5";
            // 
            // dd
            // 
            this.dd.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dd.HeaderText = "-2";
            this.dd.Name = "dd";
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "-1";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.HeaderText = "0";
            this.Column2.MinimumWidth = 105;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "+1";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.HeaderText = "+2";
            this.Column4.Name = "Column4";
            // 
            // Column7
            // 
            this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column7.HeaderText = "+3";
            this.Column7.Name = "Column7";
            // 
            // Column8
            // 
            this.Column8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column8.HeaderText = "+4";
            this.Column8.Name = "Column8";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel3.Controls.Add(this.btnLeft, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.btnRight, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.lblFileDate, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.btnChannelSet, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.lblTimeInterval, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.cbDataType, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.cbChannel, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(985, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(292, 220);
            this.tableLayoutPanel3.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 33);
            this.label3.TabIndex = 10;
            this.label3.Text = "Data To Show";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbDataType
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.cbDataType, 2);
            this.cbDataType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbDataType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDataType.FormattingEnabled = true;
            this.cbDataType.Location = new System.Drawing.Point(119, 69);
            this.cbDataType.Name = "cbDataType";
            this.cbDataType.Size = new System.Drawing.Size(170, 27);
            this.cbDataType.TabIndex = 9;
            // 
            // cbChannel
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.cbChannel, 2);
            this.cbChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChannel.FormattingEnabled = true;
            this.cbChannel.Location = new System.Drawing.Point(119, 3);
            this.cbChannel.Name = "cbChannel";
            this.cbChannel.Size = new System.Drawing.Size(170, 27);
            this.cbChannel.TabIndex = 8;
            // 
            // btnLeft
            // 
            this.btnLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLeft.Location = new System.Drawing.Point(119, 36);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(81, 27);
            this.btnLeft.TabIndex = 2;
            this.btnLeft.Text = "<<";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.buttonLeft_Click);
            // 
            // btnRight
            // 
            this.btnRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRight.Location = new System.Drawing.Point(206, 36);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(83, 27);
            this.btnRight.TabIndex = 3;
            this.btnRight.Text = ">>";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.buttonRight_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 33);
            this.label1.TabIndex = 5;
            this.label1.Text = "File Date";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFileDate
            // 
            this.lblFileDate.AutoSize = true;
            this.tableLayoutPanel3.SetColumnSpan(this.lblFileDate, 2);
            this.lblFileDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFileDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFileDate.Location = new System.Drawing.Point(119, 99);
            this.lblFileDate.Name = "lblFileDate";
            this.lblFileDate.Size = new System.Drawing.Size(170, 33);
            this.lblFileDate.TabIndex = 6;
            this.lblFileDate.Text = "-";
            this.lblFileDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnChannelSet
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.btnChannelSet, 2);
            this.btnChannelSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnChannelSet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnChannelSet.Location = new System.Drawing.Point(119, 135);
            this.btnChannelSet.Name = "btnChannelSet";
            this.btnChannelSet.Size = new System.Drawing.Size(170, 82);
            this.btnChannelSet.TabIndex = 7;
            this.btnChannelSet.Text = "Set";
            this.btnChannelSet.UseVisualStyleBackColor = true;
            this.btnChannelSet.Click += new System.EventHandler(this.btnChannelSet_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 33);
            this.label2.TabIndex = 5;
            this.label2.Text = "Channel";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTimeInterval
            // 
            this.lblTimeInterval.AutoSize = true;
            this.lblTimeInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTimeInterval.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeInterval.Location = new System.Drawing.Point(3, 33);
            this.lblTimeInterval.Name = "lblTimeInterval";
            this.lblTimeInterval.Size = new System.Drawing.Size(110, 33);
            this.lblTimeInterval.TabIndex = 11;
            this.lblTimeInterval.Text = "Time Interval";
            this.lblTimeInterval.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AnalysisDataViewControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "AnalysisDataViewControl";
            this.Size = new System.Drawing.Size(1514, 913);
            this.Load += new System.EventHandler(this.DataViewControl_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanelPlotGraph.ResumeLayout(false);
            this.tableLayoutPanelDgv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnalysis)).EndInit();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }


        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private BCCustomControls.BCControls.BCRadioButton cbNetworkDriveEnable;
        private BCCustomControls.BCControls.BCRadioButton cbLocalBinUse;
        private BCCustomControls.BCControls.BCRadioButton cbLocalCsvUse;
        private BCCustomControls.BCControls.BCButton btnDataFileLoad;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelPlotGraph;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelDgv;
        private System.Windows.Forms.DataGridView dgvAnalysis;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbDataType;
        private System.Windows.Forms.ComboBox cbChannel;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFileDate;
        private System.Windows.Forms.Button btnChannelSet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTimeInterval;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dd;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
    }
}
