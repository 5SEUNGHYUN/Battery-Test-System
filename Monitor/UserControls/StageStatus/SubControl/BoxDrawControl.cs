using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Monitor.userclass.EnumClass;
using static Monitor.userclass.GlobalClass;

namespace Monitor.UserControls.StageStatus.SubControl
{
    public partial class BoxDrawControl : UserControl
    {
        private int rows_count = 6;
        public int RowsCount
        {
            get
            {
                return rows_count;
            }
            set
            {
                rows_count = value;
            }
        }

        private bool select_box = false;
        public bool SelectBox
        {
            get
            {
                return select_box;
            }
            set
            {
                select_box = value;
            }
        }

        private BoxInfo box_info_data = new BoxInfo();
        public BoxInfo BoxInfoData
        {
            get
            {
                return box_info_data;
            }
            set
            {
                box_info_data = value;
            }
        }

        const float box_margin = 3;
        private int bay = 0;
        private int floor = 0;
        private BoxMouseState mouseState;

        public BoxDrawControl()
        {
            InitializeComponent();
            box_info_data.info1 = "-";
            box_info_data.info2 = "-";
            box_info_data.info3 = "-";
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            this.SetStyle(ControlStyles.UserPaint, true);

            //base.SetStyle(ControlStyles., true);
            this.UpdateStyles();
        }
        public void box_refresh(BoxInfo box)
        {
            BoxInfoData = box;
        }

        public void refresh()
        {
            this.Invalidate();
        }

        public void BoxControlSet(int bay, int floor)
        {
            this.floor = floor;
            this.bay = bay;
        }

        private void SelectBoxDraw(PaintEventArgs pe, bool select)
        {
            var pen_shadow = new Pen(Color.Gray, 2);
            pe.Graphics.DrawLine(pen_shadow, pe.ClipRectangle.Width, 5, pe.ClipRectangle.Width, pe.ClipRectangle.Height - 5);
            pe.Graphics.DrawLine(pen_shadow, 5, pe.ClipRectangle.Height, pe.ClipRectangle.Width - 5, pe.ClipRectangle.Height);

            var rect = new RectangleF(0, 0, pe.ClipRectangle.Width - 2, pe.ClipRectangle.Height - 2);
            var pen_box = new Pen(select ? Color.Red : Color.Transparent, 2);
            using (GraphicsPath path = CreateRoundedRectanglePath(rect, 5))
            {
                pe.Graphics.DrawPath(pen_box, path);
            }
            /*
            pe.Graphics.DrawRectangle(pen_shadow, -1, -1, pe.ClipRectangle.Width+1, pe.ClipRectangle.Height+1);
            var pen_box = new Pen(select?Color.Red: Color.Transparent, 2);
            pe.Graphics.DrawRectangle(pen_box, 0, 0, pe.ClipRectangle.Width-2, pe.ClipRectangle.Height-2);
            */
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

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            var info = box_info_data;
            Color backColr = Color.White;
            var backcolor_mode = new SolidBrush(GlobalClass.Current_Mode_Color_List[info.status3]);
            var backcolor_packml = new SolidBrush(GlobalClass.Current_State_Color_List[info.status1]);

            if (info.status3 == (int)UNIT_MODE.MANUAL) backcolor_packml = new SolidBrush(GlobalClass.Current_State_Color_List[(int)CURRENT_STATE.STOPPED]);

            var _brush = new SolidBrush(Color.Black);
            var status_brush = new SolidBrush(Color.White);
            StringFormat _sf = new StringFormat();
            float w = pe.ClipRectangle.Width;
            float row_height = pe.ClipRectangle.Height / rows_count;
            BOX_VIEW_MODE view_mode = BOX_VIEW_MODE.VIEW1 | BOX_VIEW_MODE.VIEW2 | BOX_VIEW_MODE.VIEW3;
            float default_height = this.Font.GetHeight();
            if ((pe.ClipRectangle.Height / 3) <= default_height)
            {
                view_mode = BOX_VIEW_MODE.SMALL;
            }
            else if ((pe.ClipRectangle.Height / 4) <= default_height)
            {
                view_mode = BOX_VIEW_MODE.VIEW1;
            }
            else if ((pe.ClipRectangle.Height / 5) <= default_height)
            {
                view_mode = BOX_VIEW_MODE.VIEW1 | BOX_VIEW_MODE.VIEW2;
            }
            if (info.duplication_check)
            {
                backColr = Color.Yellow;
            }
            else
            {
                if (info.info1.CompareTo("-") == 0)
                {
                    backColr = SystemColors.ControlLight;
                }
                else
                {
                    double battemp = info.battemp;
                    if (battemp < 3) backColr = ColorTranslator.FromHtml("#6fc0fe");
                    else if (battemp < 12) backColr = ColorTranslator.FromHtml("#6fd2dd");
                    else if (battemp < 23) backColr = ColorTranslator.FromHtml("#71fe85");
                    else if (battemp < 34) backColr = ColorTranslator.FromHtml("#acc77c");
                    else if (battemp < 39) backColr = ColorTranslator.FromHtml("#cbaa77");
                    else if (battemp < 49) backColr = ColorTranslator.FromHtml("#fb7b6e");
                    else if (battemp < 59) backColr = ColorTranslator.FromHtml("#ef8972");
                    else if (battemp < 69) backColr = ColorTranslator.FromHtml("#f88070");
                    else backColr = ColorTranslator.FromHtml("#fd7b6f");
                }
            }
            //this.BackColor = backColr;

            this.BackColor = Color.Transparent;
            var backrect = new RectangleF(0, 0, pe.ClipRectangle.Width, pe.ClipRectangle.Height);
            var backbrush = new SolidBrush(backColr);
            using (GraphicsPath path = CreateRoundedRectanglePath(backrect, 5))
            {
                pe.Graphics.FillPath(backbrush, path);
            }

            RectangleF rect = new RectangleF(0, 0, w, row_height);
            var str = GlobalFunctionClass.FindLongestString(info.info1, info.info2, info.info3);
            Font newFont = GlobalFunctionClass.AutoFontSize(g, this.Font, w - (box_margin * 4), row_height, str);


#if false

            var okng = new SolidBrush(info.PLCconnectstate ? Color.Green:Color.Red);
            g.FillEllipse(okng, box_margin, box_margin, default_height - (box_margin ), default_height - (box_margin ));
#else

            g.SmoothingMode = SmoothingMode.AntiAlias;
            //Color mainColor = info.PLCconnectstate ? Color.Green : Color.DarkGray; //PLC사용시 사용
            Color mainColor = info.SBCconnectstate ? Color.Green : Color.DarkGray; //제이스텍용
            if (info.SBCconnectstate)
            {
                mainColor = info.interlock ? Color.Yellow : mainColor;
                mainColor = info.alarm ? Color.Red : mainColor;
            }

            // 엠보싱 효과를 위한 두 가지 색상
            Color lightColor = ControlPaint.Light(mainColor, 0.01f);
            Color darkColor = ControlPaint.Dark(mainColor, 0.01f);
            RectangleF state_rect = new RectangleF(box_margin, box_margin, default_height - (box_margin), default_height - (box_margin));

            // 내부 원 그리기
            using (SolidBrush brush = new SolidBrush(mainColor))
            {
                g.FillEllipse(brush, state_rect);
            }

            // 엠보싱 효과
            using (Pen lightPen = new Pen(lightColor, 2))
            using (Pen darkPen = new Pen(darkColor, 2))
            {
                // 상단 왼쪽 부분 (밝은 음영)
                g.DrawArc(lightPen, state_rect, 135, 180);

                // 하단 오른쪽 부분 (어두운 음영)
                g.DrawArc(darkPen, state_rect, 315, 180);
            }
#endif
            //g.DrawImage(info.PLCconnectstate? Monitor.Properties.Resources.ok:Monitor.Properties.Resources.ng_red, box_margin, box_margin, default_height, default_height);
            _sf.LineAlignment = StringAlignment.Center;
            _sf.Alignment = StringAlignment.Near;

            //var newTopFont = GlobalFunctionClass.AutoFontSize(g, this.Font, (w/2)- (default_height - (box_margin)), row_height, STATION.PreCharge.ToString());
            var newTopFont = GlobalFunctionClass.AutoFontSize(g, this.Font, (w / 2), row_height, STATION.Formation.ToString());

            g.DrawString(info.station.ToString(), newTopFont, _brush, box_margin + default_height + box_margin, box_margin + (float)(default_height / 2.0), _sf);
            //g.DrawString("PLC#" + bay.ToString(), this.Font, _brush, box_margin + default_height + box_margin, box_margin + (float)(default_height / 2.0), _sf);
            Color tray_color = Color.Gray;
            if(info.tray_detect)
            {
                if(info.tray_engage) tray_color = Color.Lime;
                else tray_color = Color.Green;
            }
            var tray_detect_brush = new SolidBrush(tray_color);
            _sf.Alignment = StringAlignment.Far;
            //g.DrawString(((6 * bay) + (floor + 1)).ToString("D3"), this.Font, stage_num_brush, w - box_margin, box_margin + (float)(default_height / 2.0), _sf);
            //g.DrawString( "TRAY", newTopFont, tray_detect_brush, w - box_margin, box_margin + (float)(default_height / 2.0), _sf);
            string tary_name = "TRAY";
            switch(info.tray_type)
            {
                case SENSOR_CHECK_TRAY_TYPE.Calibration_Tray:
                    tary_name = "CAL";
                    break;
                case SENSOR_CHECK_TRAY_TYPE.DMC_Cleaning_Jig:
                    tary_name = "CAL";
                    break;
            }
            //g.DrawString("TRAY", newTopFont, tray_detect_brush, w - box_margin, box_margin + (float)(default_height / 2.0), _sf); //트레이 감지센서가 확인되면 활성화시키고 조건 변경, 제이스텍

            _sf.Alignment = StringAlignment.Center;
            if (view_mode != BOX_VIEW_MODE.SMALL)
            {
                if ((view_mode & BOX_VIEW_MODE.VIEW1) > 0)
                {
                    rect.Location = new PointF(0, box_margin + default_height);
                    g.DrawString(info.info1, newFont, _brush, rect, _sf);
                }
                if ((view_mode & BOX_VIEW_MODE.VIEW2) > 0)
                {
                    rect.Location = new PointF(0, box_margin + default_height + row_height);
                    g.DrawString(info.info2, newFont, _brush, rect, _sf);
                }
                if ((view_mode & BOX_VIEW_MODE.VIEW3) > 0)
                {
                    rect.Location = new PointF(0, box_margin + default_height + row_height + row_height);
                    g.DrawString(info.info3, newFont, _brush, rect, _sf);
                }
            }
            rect.Size = new SizeF(w - (box_margin * 2), default_height - (box_margin * 1));
            rect.Location = new PointF((box_margin * 1), pe.ClipRectangle.Height - ((default_height * 2)));
            using (GraphicsPath path = CreateRoundedRectanglePath(rect, 5))
            {
                g.FillPath(backcolor_mode, path);
                g.DrawString(GlobalClass.Current_Mode_List[info.status3], this.Font, status_brush, rect, _sf);
            }
            //g.FillRectangle(backcolor_mode, rect);
            //g.DrawString(GlobalClass.Current_Mode_List[info.status3], this.Font, status_brush, rect, _sf);
            string packml = string.Empty;
            //"Connected" : "Disconnected"
            if (!info.SBCconnectstate)
            {
                packml = "DISCONNECT";
            }
            else
            {
                //if (info.status1 >= 0)
                //{
                //    if (info.status3 == (int)UNIT_MODE.MANUAL)
                //        packml = CURRENT_STATE.STOPPED.ToString();
                //    else packml = ((GlobalClass.CURRENT_STATE)info.status1).ToString();
                //}

                packml = "CONNECT";
            }
            rect.Location = new PointF((box_margin * 1), pe.ClipRectangle.Height - (default_height + 1));
            
            using (GraphicsPath path = CreateRoundedRectanglePath(rect, 5))
            {
                g.FillPath(backcolor_packml, path);
                g.DrawString(packml, this.Font, status_brush, rect, _sf);
            }
            //g.FillRectangle(backcolor_packml, rect);
            //g.DrawString(packml, this.Font, status_brush, rect, _sf);

            SelectBoxDraw(pe, select_box);
        }

        int MouseDownX = 0;
        int MouseDownY = 0;
        public void MouseSet(BoxMouseState bms, int x, int y)
        {
            mouseState = bms;
            MouseDownX = x;
            MouseDownY = y;
            this.Invalidate();
        }

        private bool isOverlapping(int px1, int py1, int px2, int py2, int x1, int y1, int x2, int y2)
        {
            // 사각형 2가 사각형 1의 완전히 왼쪽, 오른쪽, 위, 또는 아래에 있는 경우, 겹치지 않음
            if (x2 < px1 || x1 > px2 || y2 < py1 || y1 > py2)
                return false; // 겹치지 않음
            else
                return true; // 겹침
        }

        public void MouseMoveSet(int px2, int py2)
        {
            int px1 = MouseDownX;
            int py1 = MouseDownY;
            int x1 = this.Location.X;
            int y1 = this.Location.Y;
            int x2 = this.Location.X + this.Width;
            int y2 = this.Location.Y + this.Height;

            if (px2 < px1)
            {
                int pp = px1;
                px1 = px2;
                px2 = pp;
            }
            if (py2 < py1)
            {
                int pp = py1;
                py1 = py2;
                py2 = pp;
            }
            if (isOverlapping(px1, py1, px2, py2, x1, y1, x2, y2))
            {
                switch (mouseState)
                {
                    case BoxMouseState.NONE:
                        break;
                    case BoxMouseState.DOWN:
                        this.select_box = true;
                        break;
                    case BoxMouseState.UP:
                        break;
                    case BoxMouseState.CTRL:
                        break;
                }
            }
            else
            {
                switch (mouseState)
                {
                    case BoxMouseState.NONE:
                        break;
                    case BoxMouseState.DOWN:
                        this.select_box = false;
                        break;
                    case BoxMouseState.UP:
                        break;
                    case BoxMouseState.CTRL:
                        break;
                }
            }
            this.Invalidate();
        }

        public delegate void MouseDown_EventHandler(Point pos, MouseEventArgs e);
        public event MouseDown_EventHandler MouseDown_Event;
        private void BoxDrawControl_MouseDown(object sender, MouseEventArgs e)
        {
            Point setXY = this.PointToClient(new Point(Cursor.Position.X, Cursor.Position.Y));
            setXY.X = setXY.X + this.Location.X;
            setXY.Y = setXY.Y + this.Location.Y;
            MouseDown_Event(setXY, e);

            if (this.select_box)
            {
                // 우클릭인 경우 제외
                if (e.Button == MouseButtons.Left)
                {
                    this.select_box = false;
                }
            }
            else
            {
                this.select_box = true;
            }
            this.Invalidate();
        }

        public delegate void MouseUp_EventHandler(object sender, MouseEventArgs e);
        public event MouseUp_EventHandler MouseUp_Event;
        private void BoxDrawControl_MouseUp(object sender, MouseEventArgs e)
        {
            MouseUp_Event(sender, e);
        }

        public delegate void MouseMove_EventHandler(Point pos);
        public event MouseMove_EventHandler MouseMove_Event;

        private void BoxDrawControl_MouseMove(object sender, MouseEventArgs e)
        {

            if (mouseState == BoxMouseState.DOWN)
            {
                System.Windows.Forms.Control control = (System.Windows.Forms.Control)sender;
                Point setXY = this.PointToClient(new Point(Cursor.Position.X, Cursor.Position.Y));
                setXY.X = setXY.X + this.Location.X;
                setXY.Y = setXY.Y + this.Location.Y;
                MouseMove_Event(setXY);
            }
        }

        public delegate void MouseClick_EventHandler(BoxDrawControl b, BoxMouseState bms, MouseEventArgs e);
        public event MouseClick_EventHandler MouseClick_Event;
        private void BoxDrawControl_MouseClick(object sender, MouseEventArgs e)
        {
            MouseClick_Event(this, mouseState, e);
        }

        public delegate void MenuChange(bool stagestatus, int col, int row, bool boxviewcontrolCall, int pageindex, int subpageindex, bool dataview, DateTime viewdate, string viewfilename);
        public event MenuChange menuchage;
        private void BoxDrawControl_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            bool search_chamber = false;
            for (int i = 0; i < GlobalClass.Chamber.Length; i++)
            {
                if ((GlobalClass.Chamber[i].bay == bay) && (GlobalClass.Chamber[i].floor == floor))
                {
                    GlobalClass.SetChamberIndex(i);
                    QueueClass.ChamberSelectQueue.Clear();
                    QueueClass.ChamberSelectQueue.Enqueue(i);
                    search_chamber = true;
                    break;
                }
            }
            menuchage(true, bay, floor, false, (int)PageIndex.StageStatus, 0, false, DateTime.Now, string.Empty);
            if (!search_chamber) GlobalFunctionClass.PopupWarning("The chamber is not connected. Please check the network connection.");
        }
    }
}
