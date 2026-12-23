using Monitor.form;
using Monitor.Signalr;
using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;

namespace Monitor.UserControls.StageStatus.SubControl
{
    public partial class BoxViewControl : UserControl
    {
        Label[] bay_num = new Label[GlobalClass.BAY_COUNT];
        Label[] floor_num = new Label[GlobalClass.FLOOR_COUNT];
        BoxDrawControl[,] BoxControls = new BoxDrawControl[GlobalClass.BAY_COUNT, GlobalClass.FLOOR_COUNT];
        Panel panelColorBase = new Panel();


        frmMain frm = null;

        public BoxViewControl(frmMain frm)
        {
            InitializeComponent();
            if (frm != null) this.frm = frm;
            this.DoubleBuffered = true;
            this.Dock = DockStyle.Fill;
            this.SuspendLayout();
            GlobalFunctionClass.DoubleBuffered(tableLayoutPanel1, true);
            tableLayoutPanel1.AutoSize = false;
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.RowCount = GlobalClass.FLOOR_COUNT + 2;
            tableLayoutPanel1.ColumnCount = GlobalClass.BAY_COUNT + 1;
            for (int i = 0; i < tableLayoutPanel1.RowCount; i++)
            {
                if (i == 0)
                    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
                else if (i == (tableLayoutPanel1.RowCount - 1))
                    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
                else
                    tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            }

            for (int i = 0; i < tableLayoutPanel1.ColumnCount; i++)
            {
                if (i == 0)
                    tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
                else
                    tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            }

            for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
            {
                bay_num[i] = new Label();
                bay_num[i].AutoSize = true;
                bay_num[i].Text = (i + 1).ToString();
                bay_num[i].Dock = DockStyle.Fill;
                bay_num[i].TextAlign = ContentAlignment.MiddleCenter;
                bay_num[i].MouseDown += tableLayoutPanel1_MouseDown;
                bay_num[i].MouseMove += tableLayoutPanel1_MouseMove;
                bay_num[i].MouseUp += tableLayoutPanel1_MouseUp;
                tableLayoutPanel1.Controls.Add(bay_num[i], i + 1, 0);
            }

            for (int i = 0; i < GlobalClass.FLOOR_COUNT; i++)
            {
                floor_num[i] = new Label();
                floor_num[i].AutoSize = true;
                floor_num[i].Text = (GlobalClass.FLOOR_COUNT - i).ToString()/* + "F"*/;
                floor_num[i].Dock = DockStyle.Fill;
                floor_num[i].TextAlign = ContentAlignment.MiddleCenter;
                floor_num[i].MouseDown += tableLayoutPanel1_MouseDown;
                floor_num[i].MouseMove += tableLayoutPanel1_MouseMove;
                floor_num[i].MouseUp += tableLayoutPanel1_MouseUp;
                tableLayoutPanel1.Controls.Add(floor_num[i], 0, i + 1);
            }

            for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
            {
                for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                {
                    BoxControls[i, j] = new BoxDrawControl();
                    BoxControls[i, j].AutoSize = false;
                    BoxControls[i, j].BoxControlSet(i + 1, j + 1);
                    BoxControls[i, j].Dock = DockStyle.Fill;
                    //BoxControls[i, j].Padding = new Padding(2, 2, 2, 2); // red 테두리 공간
                    //cmsMenu.Con = box[box_index];
                    BoxControls[i, j].ContextMenuStrip = cmsMenu;
                    tableLayoutPanel1.Controls.Add(BoxControls[i, j], i + 1, GlobalClass.FLOOR_COUNT - j);
                }
            }
            GlobalFunctionClass.DoubleBuffered(panelColorBase, true);
            GlobalFunctionClass.ResizeRedraw(panelColorBase, true);
            tableLayoutPanel1.Controls.Add(panelColorBase, 1, tableLayoutPanel1.RowCount - 1);
            tableLayoutPanel1.SetColumnSpan(panelColorBase, tableLayoutPanel1.ColumnCount - 1);
            panelColorBase.Dock = DockStyle.Fill;

            this.panelColorBase.Paint += new PaintEventHandler(this.Panel_Gradient1);

            for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
            {
                for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                {
                    //BoxControls[i, j].menuchage += new BoxControl.MenuChange(MenuChage);
                    BoxControls[i, j].menuchage += new BoxDrawControl.MenuChange(MenuChage);
                    BoxControls[i, j].MouseDown_Event += Box_MouseDown;
                    BoxControls[i, j].MouseUp_Event += tableLayoutPanel1_MouseUp;
                    BoxControls[i, j].MouseMove_Event += Box_MouseMove;
                    BoxControls[i, j].MouseClick_Event += Box_MouseClick;
                }
            }
            tableLayoutPanel1.ResumeLayout();
            this.ResumeLayout();
            timerRealData.Enabled = true;
        }


        public event CalMenuChange cal_menuchage;
        public delegate void CalMenuChange(bool stagestatus, int col, int row, bool boxviewcontrolCall, int pageindex, int subpageindex, bool dataview, DateTime viewdate, string viewfilename);

        private void MenuChage(bool index, int col, int row, bool boxviewcontrolCall, int pageindex, int subpageindex, bool dataview, DateTime viewdate, string viewfilename)
        {
            if (this.frm != null)
                frm.Menu_Change(index, col, row, boxviewcontrolCall, pageindex, subpageindex, dataview, viewdate, viewfilename);
            else cal_menuchage(index, col, row, boxviewcontrolCall, pageindex, subpageindex, dataview, viewdate, viewfilename);
        }

        private GraphicsPath CreateRoundedRectanglePath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = radius * 2;
            SizeF size = new SizeF(diameter, diameter);
            RectangleF arc = new RectangleF(rect.Location, size);

            // Top-left corner
            path.AddArc(arc, 180, 90);

            // Top-right corner
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Bottom-right corner
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Bottom-left corner
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        private void Panel_Gradient1(object sender, PaintEventArgs e)
        {

            Panel p = sender as Panel;
            Color c1 = ColorTranslator.FromHtml("#6fc0fe");
            Color c2 = ColorTranslator.FromHtml("#6fd2dd");
            Color c3 = ColorTranslator.FromHtml("#71fe85");
            Color c4 = ColorTranslator.FromHtml("#acc77c");
            Color c5 = ColorTranslator.FromHtml("#cbaa77");
            Color c6 = ColorTranslator.FromHtml("#fb7b6e");
            Color c7 = ColorTranslator.FromHtml("#ef8972");
            Color c8 = ColorTranslator.FromHtml("#f88070");
            Color c9 = ColorTranslator.FromHtml("#fd7b6f");

            LinearGradientBrush br = new LinearGradientBrush(p.ClientRectangle, Color.Black, Color.Black, 0, false);
            ColorBlend cb = new ColorBlend();

            cb.Positions = new[] { 0, 0.14f, 0.28f, 0.42f, 0.48f, 0.60f, 0.73f, 0.85f, 1 };
            cb.Colors = new[] { c1, c2, c3, c4, c5, c6, c7, c8, c9 };
            br.InterpolationColors = cb;
            br.RotateTransform(45);

            using (GraphicsPath path = CreateRoundedRectanglePath(p.ClientRectangle, 5))
            {
                e.Graphics.FillPath(br, path);
            }


            var sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString("0℃", this.Font, Brushes.White, (p.Width / 6), (p.Height / 2), sf);
            e.Graphics.DrawString("40℃", this.Font, Brushes.White, (p.Width / 6) * 3, (p.Height / 2), sf);
            e.Graphics.DrawString("80℃", this.Font, Brushes.White, (p.Width / 6) * 5, (p.Height / 2), sf);
        }


        private void cmsMenu_Opening(object sender, CancelEventArgs e)
        {
            if (frm == null)
            {
                e.Cancel = true;
                return;
            }
            var box_sel_index = SelectBoxSearch(BoxControls);
            if (box_sel_index.Count <= 0)
            {
                GlobalFunctionClass.PopupWarning("Please select chamber.");
                e.Cancel = true;
                return;
            }
            var chamber = GlobalClass.Chamber[box_sel_index[0]];
            ContextMenuStrip cms = sender as ContextMenuStrip;

            ToolStripItem item = cms.Items["tsmStageName"];
            // ToolStripMenuItem을 찾았을 경우
            if (item is ToolStripMenuItem)
            {
                ToolStripMenuItem menuItem = (ToolStripMenuItem)item;
                menuItem.Text = string.Format("{0}-{1} Chamber", chamber.bay, chamber.floor);
            }

            if (chamber.enable)
            {
                string mode1 = "Production Mode";
                string mode2 = "Manual Mode";
                switch (chamber.Status.unit_mode)
                {
                    case UNIT_MODE.PRODUCT:
                        mode1 = "Maint Mode";
                        mode2 = "Manual Mode";
                        break;
                    case UNIT_MODE.MAINT:
                        mode1 = "Production Mode";
                        mode2 = "Manual Mode";
                        break;
                    case UNIT_MODE.MANUAL:
                        mode1 = "Production Mode";
                        mode2 = "Maint Mode";
                        break;
                }

                ToolStripItem item1 = cms.Items["tsmiModeChange1"];
                if (item1 is ToolStripMenuItem)
                {
                    ToolStripMenuItem menuItem = (ToolStripMenuItem)item1;
                    menuItem.Text = mode1;
                }

                ToolStripItem item2 = cms.Items["tsmiModeChange2"];
                if (item2 is ToolStripMenuItem)
                {
                    ToolStripMenuItem menuItem = (ToolStripMenuItem)item2;
                    menuItem.Text = mode2;
                }
            }
        }

        private void Screen_Click(object sender, EventArgs e)
        {
            var box_sel_index = SelectBoxSearch(BoxControls);
            if (box_sel_index.Count != 1)
            {
                GlobalFunctionClass.PopupWarning("Please select only one chamber.");
                return;
            }

            int chamber_index = box_sel_index[0];
            if ((chamber_index >= 0) && (chamber_index < GlobalClass.Chamber.Length))
            {
                var chamber = GlobalClass.Chamber[chamber_index];
                ToolStripItem tsi = sender as ToolStripItem;
                switch (tsi.Name)
                {
                    case nameof(tsmiRealTime):
                        {
                            MenuChage(true, chamber.bay, chamber.floor, false, (int)PageIndex.StageStatus, (int)StageSubPageIndex.RealChannel, false, DateTime.Now, string.Empty);
                        }
                        break;
                    case nameof(tsmiOperation):
                        {
                            MenuChage(true, chamber.bay, chamber.floor, false, (int)PageIndex.StageStatus, (int)StageSubPageIndex.Operation, false, DateTime.Now, string.Empty);
                        }
                        break;
                    case nameof(tsmiResult):
                        {
                            MenuChage(true, chamber.bay, chamber.floor, false, (int)PageIndex.DataView, (int)DataSubPageIndex.Result, false, DateTime.Now, string.Empty);
                        }
                        break;
                    case nameof(tsmiChartView):
                        {
                            MenuChage(true, chamber.bay, chamber.floor, false, (int)PageIndex.ChartView, (int)DataSubPageIndex.Result, false, DateTime.Now, string.Empty);
                        }
                        break;
                        
                }
            }
        }

        private List<int> SelectBoxSearch(BoxDrawControl[,] boxs)
        {
            List<Int32> box_sel_index = new List<Int32>();
            box_sel_index.Clear();
            for (int i = 0; i < GlobalClass.BOX_COUNT; i++)
            {
                if (GlobalClass.Chamber[i].enable)
                {
                    var chamber = GlobalClass.Chamber[i];
                    if((chamber.bay>0) &&(chamber.floor>0))
                    {
                        if (boxs[chamber.bay - 1, chamber.floor - 1].SelectBox)
                        {
                            box_sel_index.Add(i);
                        }
                    }
                }
            }
            return box_sel_index;

        }
        private void Operation_Click(object sender, EventArgs e)
        {
            ToolStripItem tsi = sender as ToolStripItem;
            var box_sel_index = SelectBoxSearch(BoxControls);
            foreach (int chamber_index in box_sel_index)
            {
                var chamber = GlobalClass.Chamber[chamber_index];
                if (chamber.enable)
                {
                    switch (tsi.Name)
                    {
                        case nameof(tsmiAlarmOff):
                            {
                                if (chamber.enable)
                                {
                                    if (chamber.plc_connected)
                                    {
                                        ControlCommandData ccd = new ControlCommandData();
                                        ccd.cmd = CONTROL_COMMAND.ALARM_RESET;
                                        chamber.PLCCommand(ccd);
                                        GlobalFunctionClass.PopupSuccess("Alarm Off Execute");
                                    }
                                    else GlobalFunctionClass.PopupWarning("Alarm Off Fail");
                                }
                            }
                            break;
                        case nameof(tsmiReset):
                            {
                                if (chamber.enable)
                                {
                                    chamber.OperCommand(OPERATION_COMMAND.RESET);
                                }
                                else GlobalFunctionClass.PopupWarning("Chamber inactivation status");
                            }
                            break;
                        case nameof(tsmiEmergencyStop):

                            break;
                        case nameof(tsmiStop):
                            {
                                if (chamber.enable)
                                {
                                    chamber.OperCommand(OPERATION_COMMAND.STOP);
                                }
                                else GlobalFunctionClass.PopupWarning("Chamber inactivation status");
                            }
                            break;
                        case nameof(tsmiPause):
                            {
                                if (chamber.enable)
                                {
                                    chamber.OperCommand(OPERATION_COMMAND.HOLD);
                                }
                                else GlobalFunctionClass.PopupWarning("Chamber inactivation status");
                            }
                            break;
                        case nameof(tsmiPauseToStart):
                            {
                                if (chamber.enable)
                                {
                                    chamber.OperCommand(OPERATION_COMMAND.UNHOLD);
                                }
                                else GlobalFunctionClass.PopupWarning("Chamber inactivation status");
                            }
                            break;
                        case nameof(tsmiNextStep):
                            {
                                if (chamber.enable)
                                {
                                    chamber.OperCommand(OPERATION_COMMAND.NEXT);
                                }
                                else GlobalFunctionClass.PopupWarning("Chamber inactivation status");
                            }
                            break;
                    }
                }
                else GlobalFunctionClass.PopupWarning("Chamber" + chamber.bay.ToString() + "-" + chamber.floor.ToString() + " inactivation status");
            }
        }

        private void SBCRemote_Click(object sender, EventArgs e)
        {
            ToolStripItem tsi = sender as ToolStripItem;
            var box_sel_index = SelectBoxSearch(BoxControls);
            if (box_sel_index.Count != 1)
            {
                GlobalFunctionClass.PopupWarning("Please select only one chamber.");
                return;
            }
            foreach (int chamber_index in box_sel_index)
            {
                var chamber = GlobalClass.Chamber[chamber_index];
                if (chamber.enable)
                {
                    switch (tsi.Name)
                    {
                        case nameof(tsmiTelnet):
                            frmSSHConsole fsc = new frmSSHConsole(chamber.ip_sbc);
                            fsc.Show();
                            break;
                        case nameof(tsmiSBCLog):

                            string selectedFilePath = SelectFolder();

                            if (!string.IsNullOrEmpty(selectedFilePath))
                            {
                                bool sbc_notfound = false;
                                // local copy
                                string srcurl = @"ftp://" + chamber.ip_sbc + @"/run/media/mmcblk0p2/app/history/" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                                string destpath = selectedFilePath + "\\SBC" + chamber.bay.ToString() + "-" + chamber.floor.ToString() + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";

                                FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(srcurl);
                                ftpRequest.Credentials = new NetworkCredential("root", "root");
                                ftpRequest.Method = WebRequestMethods.Ftp.DownloadFile;

                                try
                                {
                                    using (Stream ftpStream = ftpRequest.GetResponse().GetResponseStream())
                                    {
                                        using (Stream fileStream = File.Create(destpath))
                                        {
                                            byte[] buffer = new byte[10240];
                                            int bytesRead;
                                            while ((bytesRead = ftpStream.Read(buffer, 0, buffer.Length)) > 0)
                                            {
                                                fileStream.Write(buffer, 0, bytesRead);
                                            }
                                        }
                                    }
                                }
                                catch
                                {
                                    sbc_notfound = true;
                                }
                                if (sbc_notfound) GlobalFunctionClass.PopupWarning("SBC Log Download " + "Fail(File does not exist)");
                                else GlobalFunctionClass.PopupSuccess("SBC Log Download " + "Success");

                            }
                            else GlobalFunctionClass.PopupWarning("SBC Log Download " + "Fail(No folder selected)");
                            break;
                    }
                }
                else GlobalFunctionClass.PopupWarning("Chamber" + chamber.bay.ToString() + "-" + chamber.floor.ToString() + " inactivation status");
            }

        }

        private string SelectFolder()
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                DialogResult result = folderDialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(folderDialog.SelectedPath))
                {
                    return folderDialog.SelectedPath;
                }
                return string.Empty;
            }
        }
        private void CopyFiles(string srcfile, string targetfile)
        {
            File.Copy(srcfile, targetfile, true); // true: 덮어쓰기 허용
        }


        private void ModeChange_Click(object sender, EventArgs e)
        {
            ToolStripItem tsi = sender as ToolStripItem;
            var box_sel_index = SelectBoxSearch(BoxControls);
            if (box_sel_index.Count != 1)
            {
                GlobalFunctionClass.PopupWarning("Please select only one chamber.");
                return;
            }
            int chamber_index = box_sel_index[0];
            if((chamber_index>=0)&&(chamber_index<GlobalClass.Chamber.Length))
            {
                var chamber = GlobalClass.Chamber[chamber_index];

                string mode = tsi.Text;
                switch (mode)
                {
                    case "Production Mode":
                        chamber.UnitModeChange(UNIT_MODE.PRODUCT);
                        break;
                    case "Manual Mode":
                        chamber.UnitModeChange(UNIT_MODE.MANUAL);
                        break;
                    case "Maint Mode":
                        chamber.UnitModeChange(UNIT_MODE.MAINT);
                        break;
                }
            }
        }

        bool bSelectMouseDown = false;
        Point pMouseDown = new Point();
        private void Box_MouseDown(Point pos, MouseEventArgs e)
        {
            if ((System.Windows.Forms.Control.ModifierKeys & Keys.Control) != Keys.Control &&
                e.Button == MouseButtons.Left)
            {
                this.SuspendLayout();
                bSelectMouseDown = true;
                tableLayoutPanel1.SuspendLayout();
                pMouseDown.X = pos.X;
                pMouseDown.Y = pos.Y;
                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].MouseSet(BoxMouseState.DOWN, pMouseDown.X, pMouseDown.Y);
                    }
                }

                tableLayoutPanel1.ResumeLayout();
                this.ResumeLayout();
            }
        }

        private void Box_MouseMove(Point pos)
        {

            if (bSelectMouseDown)
            {
                this.SuspendLayout();
                tableLayoutPanel1.SuspendLayout();
                int x = pos.X;
                int y = pos.Y;
                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].MouseMoveSet(x, y);
                    }
                }

                tableLayoutPanel1.ResumeLayout();
                this.ResumeLayout();
            }
        }

        public void Box_MouseClick(BoxDrawControl b, BoxMouseState bms, MouseEventArgs e)
        {
            if ((System.Windows.Forms.Control.ModifierKeys & Keys.Control) != Keys.Control)
            {
                this.SuspendLayout();
                tableLayoutPanel1.SuspendLayout();

                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].SelectBox = false;
                        BoxControls[i, j].MouseSet(BoxMouseState.NONE, 0, 0);
                    }
                }
                b.SelectBox = true;
                tableLayoutPanel1.ResumeLayout();
                this.ResumeLayout();
            }
            else
            {
                // 이미 BackColor가 Red인 경우 다시 White로
                //b.BackColor = Color.Red;

                this.SuspendLayout();
                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].MouseSet(BoxMouseState.CTRL, 0, 0);
                    }
                }
                this.ResumeLayout();
            }
        }

        private void tableLayoutPanel1_MouseDown(object sender, MouseEventArgs e)
        {
            if ((System.Windows.Forms.Control.ModifierKeys & Keys.Control) != Keys.Control &&
                e.Button == MouseButtons.Left)
            {
                bSelectMouseDown = true;

                this.SuspendLayout();
                pMouseDown.X = e.X + e.Location.X;
                pMouseDown.Y = e.Y + e.Location.Y;
                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].MouseSet(BoxMouseState.DOWN, pMouseDown.X, pMouseDown.Y);
                    }
                }
                this.ResumeLayout();
            }
        }

        private void tableLayoutPanel1_MouseUp(object sender, MouseEventArgs e)
        {
            if (bSelectMouseDown)
            {
                this.SuspendLayout();
                bSelectMouseDown = false;
                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].MouseSet(BoxMouseState.NONE, 0, 0);
                    }
                }
                this.ResumeLayout();
            }
        }

        private void tableLayoutPanel1_MouseMove(object sender, MouseEventArgs e)
        {

            if (bSelectMouseDown)
            {
                this.SuspendLayout();
                for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
                {
                    for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    {
                        BoxControls[i, j].MouseMoveSet(e.X + e.Location.X, e.Y + e.Location.Y);
                    }
                }
                this.ResumeLayout();
            }
        }

        private bool[] sbcOldConnectCheck = new bool[GlobalClass.BAY_COUNT * GlobalClass.FLOOR_COUNT];
        private int OldBayCheck = 0;
        private int OldFloorCheck = 0;

        private void timerRealData_Tick(object sender, EventArgs e)
        {
            timerRealData.Enabled = false;
            string longestString = string.Empty;
            this.SuspendLayout();
            var sel_box = new BoxInfo();

            for (int i = 0; i < GlobalClass.BAY_COUNT * GlobalClass.FLOOR_COUNT; i++)
            {
                var chamber = GlobalClass.Chamber[i];

                if (chamber.enable)
                {
                    sel_box.station = chamber.station;
                    sel_box.name = chamber.bay.ToString() + "-" + chamber.floor.ToString();
                    sel_box.status1 = (int)chamber.Status.current_state;
                    if (chamber.Status.key_mode == KEY_MODE.REMOTE)
                        sel_box.status3 = (int)chamber.Status.unit_mode;
                    else
                    {
                        sel_box.status3 = 0;
                    }
                    sel_box.PLCconnectstate = chamber.plc_connected;
                    sel_box.SBCconnectstate = chamber.sbc_connected;
                    sel_box.interlock = chamber.InterlockOccur;
                    sel_box.alarm = chamber.CurrentAlarmsList().Count > 0;
                    sel_box.tray_detect = (!chamber.Plc.PLC_Input.pre.TrayDetectIn) && (!chamber.Plc.PLC_Input.pre.TrayDetectOut);
                    sel_box.tray_engage = false;
                    sel_box.tray_type =chamber.Status.tray_type;
                    if (chamber.Plc.PLC_Motor_Drive_Read_Bit.StandStill)
                    {
                        float error_range = 1;
                        int pos_index = chamber.Plc.PLC_Motor_Drive_Value.MovePosIndex;
                        float act_pos = chamber.Plc.PLC_Motor_Drive_Read_Value.ActualPosition;
                        if(pos_index==0)
                        {
                            float cmd_pos = chamber.Plc.PLC_Motor_Drive_Read_Value.Position_1_Feed;
                            if ((act_pos <= (cmd_pos + error_range)) && (act_pos >= (cmd_pos - error_range))) sel_box.tray_engage = true;
                        }
                    }

                    


                    double avg = 0;
                    int enable_sensor_count = 0;
                    bool sensor_not_connected = false;
                    for (int k = 0; k < GlobalClass.MAX_CHANNEL; k++)
                    {
                        if (chamber.Box.mnt.batttemperature[k] < 200)
                        {
                            avg += chamber.Box.mnt.batttemperature[k];
                            enable_sensor_count++;
                        }
                        else sensor_not_connected = true;
                    }
                    sel_box.battemp = (avg / enable_sensor_count);

                    if (this.frm != null)
                    {
                        if(sensor_not_connected)
                            sel_box.info1 = sel_box.battemp.ToString("F1") + "℃(not connected)";
                        else sel_box.info1 = sel_box.battemp.ToString("F1") + "℃"; // battemp
                        sel_box.info2 = chamber.tray_id; // tray id
                        sel_box.info3 = "STEP " + chamber.Box.mnt.ch[0].step_num.ToString(); // step
                    }
                    else
                    {

                        var cal_time = GlobalFunctionClass.time_t2DateTime(chamber.Box.mnt.cal_time.time);
                        sel_box.info1 = "PRE : " + cal_time.ToString("yyyy-MM-dd HH:mm:ss");
                        sel_box.info2 = "NEXT : " + cal_time.AddMonths(SettingInfoClass.CalibrationSchedule).ToString("yyyy-MM-dd HH:mm:ss");
                        
                        sel_box.info3 = "VER : " + (chamber.Box.mnt.ch_ver[0] / 10.0f).ToString("F1");
                    }
                    sel_box.bay = chamber.bay;
                    sel_box.floor = chamber.floor;
                    sel_box.duplication_check = false;
                }
                else
                {
                    sel_box.name = "0-0";
                    sel_box.status1 = 0;
                    sel_box.status3 = 0;
                    sel_box.PLCconnectstate = false;
                    sel_box.SBCconnectstate = false;
                    sel_box.info1 = "-"; // battemp
                    sel_box.info2 = "-"; // tray id
                    sel_box.info3 = "-"; // step
                    sel_box.bay = 0;
                    sel_box.floor = 0;
                    sel_box.battemp = 0;
                    sel_box.duplication_check = false;
                }
                var str = GlobalFunctionClass.FindLongestString(sel_box.info1, sel_box.info2, sel_box.info3);
                if (longestString.Length < str.Length) longestString = str;

                if (sel_box.SBCconnectstate)
                {
                    OldBayCheck = chamber.bay;
                    OldFloorCheck = chamber.floor;
                    sbcOldConnectCheck[i] = sel_box.SBCconnectstate;
                }

                if ((!chamber.sbc_connected && sbcOldConnectCheck[i]) && (OldBayCheck > 0) && (OldFloorCheck > 0))
                {
                    BoxControls[(OldBayCheck - 1), (OldFloorCheck - 1)].box_refresh(sel_box);
                    OldBayCheck = 0;
                    OldFloorCheck = 0;
                    sbcOldConnectCheck[i] = chamber.sbc_connected;
                }

                if ((chamber.bay > 0) && (chamber.floor > 0))
                {
                    BoxControls[(chamber.bay - 1), (chamber.floor - 1)].box_refresh(sel_box);
                }
            }

            for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
            {
                for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                    BoxControls[i, j].refresh();
            }
                

            /*
            var newfont = GlobalFunctionClass.AutoFontSize(BoxControls[0, 0].GetLabel(), longestString);
            //Trace.WriteLine(longestString + " font size:" + newfont.SizeInPoints.ToString());
            for (int i = 0; i < GlobalClass.BAY_COUNT; i++)
            {
                for (int j = 0; j < GlobalClass.FLOOR_COUNT; j++)
                {
                    BoxControls[i, j].SetFont(newfont);
                }
            }*/

            this.ResumeLayout();
            timerRealData.Enabled = true;
        }

        private void showAlarmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form fc = Application.OpenForms["frmAlarm"];
            if (fc != null)
            {
                fc.Focus();
            }
            else
            {
                frmAlarm AlarmMessageViewer = new frmAlarm();
                AlarmMessageViewer.StartPosition = FormStartPosition.CenterScreen;
                AlarmMessageViewer.Show();
            }
        }

        private void showInterlockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            var box_sel_index = SelectBoxSearch(BoxControls);
            if (box_sel_index.Count != 1)
            {
                GlobalFunctionClass.PopupWarning("Please select only one chamber.");
                return;
            }
            foreach (int chamber_index in box_sel_index)
            {
                if(chamber_index>=0)
                {
                    var chamber = GlobalClass.Chamber[chamber_index];
                    FA3_INTERLOCK_NAME[] chamber_interlock_list = new FA3_INTERLOCK_NAME[0];
                    if (chamber.InterlockOccur)
                    {
                        chamber_interlock_list = chamber.ProcessInterlockList.ToArray();
                    }
                    frmPLCInterLock fpil = new frmPLCInterLock(chamber,chamber_interlock_list, chamber.bay, chamber.floor);
                    fpil.Show();
                }
            }
        }
    }
}
