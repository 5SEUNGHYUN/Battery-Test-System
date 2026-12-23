using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using System.Reflection;

namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    public partial class FanTempControl : UserControl
    {
        private const int MAX_CH = 72;
        private const int MAX_FAN = 18;

        private eMODE currentmode = eMODE.TEMP_FAN_NORMAL;
        private string[] _tempValue = new string[MAX_CH];
        private string[] _fanValue = new string[MAX_FAN];

        private string temp_min = string.Empty;
        public string Temp_Min
        {
            set
            {
                temp_min = value;
            }
        }
        private string temp_max = string.Empty;
        public string Temp_Max
        {
            set
            {
                temp_max = value;
            }
        }
        private string temp_avg = string.Empty;
        public string Temp_Avg
        {
            set
            {
                temp_avg = value;
            }
        }

        public enum eMODE : int
        {
            TEMP_FAN_NORMAL,
            TEMP_FAN_SINGLE,
            TEMP_FAN_NORMAL_REVERSE,
            TEMP_FAN_SINGLE_REVERSE
        }

        public FanTempControl()
        {
            InitializeComponent();

            Pb_DoubleBuffered(pbFanTempGraphic, true);

            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();

            Array.Clear(_tempValue, 0, _tempValue.Length);
            Array.Clear(_fanValue, 0, _fanValue.Length);
            for (int i = 0; i < MAX_CH; i++)
            {
                _tempValue[i] = "0.0℃";
            }
            for (int i = 0; i < MAX_FAN; i++)
            {
                _fanValue[i] = "0";
            }
        }

        [Category("Properties")]
        [Description("Current Mode")]
        public eMODE CurrentMode
        {
            get
            {
                return currentmode;
            }
            set
            {
                currentmode = value;
                switch (currentmode)
                {
                    case eMODE.TEMP_FAN_NORMAL:
                        pbFanTempGraphic.Image = Properties.Resources.Temp_Fan_Normal_Empty;
                        break;
                    case eMODE.TEMP_FAN_SINGLE:
                        pbFanTempGraphic.Image = Properties.Resources.Temp_Fan_Normal_Empty;
                        break;
                    case eMODE.TEMP_FAN_NORMAL_REVERSE:
                        pbFanTempGraphic.Image = Properties.Resources.Temp_Fan_Normal_Empty_reverse;
                        break;
                    case eMODE.TEMP_FAN_SINGLE_REVERSE:
                        pbFanTempGraphic.Image = Properties.Resources.Temp_Fan_Normal_Empty_reverse;
                        break;
                }
            }
        }

        #region Properties
        [Category("Properties"), Description("Temperature Value")]
        public string[] TempValue
        {
            get
            {
                return _tempValue;
            }
            set
            {
                _tempValue = value;
                pbFanTempGraphic.Invalidate();
            }
        }
        [Category("Properties"), Description("Fan Value")]
        public string[] FanValue
        {
            get
            {
                return _fanValue;
            }
            set
            {
                _fanValue = value;
                pbFanTempGraphic.Invalidate();
            }
        }
        #endregion



        #region Event Function
        private void Pb_DoubleBuffered(PictureBox pic, bool setting)
        {
            Type dgvType = pic.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                  BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(pic, setting, null);
        }

        private Font AutoFontSize(Graphics g, Font font, float w, float h, string text)
        {

            // 현재 폰트 설정
            Font currentFont = font;

            // 전체 문자열의 크기 측정 (공백 포함)
            SizeF textSize = g.MeasureString(text, currentFont);

            // 라벨의 너비와 높이
            float labelWidth = w;
            float labelHeight = h;

            // 너비와 높이 비율 계산
            float widthFactor = labelWidth / textSize.Width;
            float heightFactor = labelHeight / textSize.Height;

            // 보다 작은 비율 선택 (너비와 높이가 라벨에 맞게 들어갈 수 있는 비율)
            float scaleFactor = Math.Min(widthFactor, heightFactor);

            // 새로운 폰트 크기 계산
            float newSize = currentFont.SizeInPoints * scaleFactor;

            if (newSize > 20) newSize = 20;
            if (newSize <= 0) newSize = 1;
            //Trace.WriteLine("label.Width:" + label.Width.ToString() + " textSize.Width:" + textSize.Width.ToString() + " scaleFactor:" + scaleFactor.ToString() + " font newSize:" + newSize.ToString());
            // 새로운 폰트 생성
            Font newFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);

            return newFont;
        }

        private string FindLongestString(string str1, string str2)
        {
            string longest = str1;

            if (str2.Length > longest.Length)
            {
                longest = str2;
            }
            return longest;
        }

        private void pbFanTempGraphic_Paint(object sender, PaintEventArgs e)
        {
            // 여기에 label말고  drawstring으로 그리기
            // paint로하면 string, color같은거 get,set으로 받아서써야함
            Graphics g = e.Graphics;

            float scaleFactor = Math.Min((float)pbFanTempGraphic.Width / pbFanTempGraphic.Image.Width,
                                             (float)pbFanTempGraphic.Height / pbFanTempGraphic.Image.Height);
            float scaleFactorX = pbFanTempGraphic.Size.Width;
            float scaleFactorY = pbFanTempGraphic.Size.Height;

            Font _tempFont = new Font(this.Font.FontFamily, 6 * scaleFactor, FontStyle.Bold);
            Font _fanFont = new Font(this.Font.FontFamily, 8 * scaleFactor, FontStyle.Bold);
            SolidBrush _brush = new SolidBrush(Color.Black);
            SolidBrush _brushR = new SolidBrush(Color.Red);
            StringFormat _batnamesf = new StringFormat();
            _batnamesf.LineAlignment = StringAlignment.Center;
            _batnamesf.Alignment = StringAlignment.Center;
            Pen penBox = new Pen(Color.Black, 2);
            Pen penBox_g = new Pen(Color.Gray, 2);


            int margin = 4;
            int locX = 146; //136
            int locY = 142;
            //int rect_width = 215;
            int rect_width = 200;
            int rect_height = 26;
            int s_rect_width = 20;
            int c_rect_width = 5;
            int c_rect_height = 5;
            RectangleF rect = new RectangleF(locX, locY, rect_width, rect_height);

            int yIndex = 0;
            try
            {
                if (currentmode > eMODE.TEMP_FAN_SINGLE) // reverse
                {
                    yIndex = 0;
                    int label_index = MAX_CH;
                    locY = 132;
                    // Temp
                    for (int i = 0; i < MAX_CH; i++)
                    {
                        label_index--;
                        // box draw 포함
                        if (i == 24)
                        {
                            locX += 254;
                            locY = 132;
                            rect_width -= 1;
                            yIndex = 0;
                        }
                        else if (i == 48)
                        {
                            locX += 253;
                            locY = 132;
                            yIndex = 0;
                        }

                        // main temp box
                        g.DrawRectangle(penBox, (int)(scaleFactorX * (locX + margin) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f), (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        g.FillRectangle(Brushes.White, (int)(scaleFactorX * (locX + margin) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f), (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));

                        // small box
                        g.DrawRectangle(penBox_g, (int)(scaleFactorX * (locX + margin * 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2) / 1000f), (int)(scaleFactorX * s_rect_width / 1000f), (int)(scaleFactorY * (rect_height - margin * 2) / 1000f));
                        g.DrawRectangle(penBox_g, (int)(scaleFactorX * (locX + rect_width - s_rect_width) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2) / 1000f), (int)(scaleFactorX * s_rect_width / 1000f), (int)(scaleFactorY * (rect_height - margin * 2) / 1000f));

                        // circle
                        g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + margin * 3) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));
                        g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + rect_width - s_rect_width + s_rect_width / 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));
                        g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + rect_width - s_rect_width - s_rect_width / 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));

                        // maint temp str
                        var str = string.Empty;
                        if (_tempValue[label_index] != null) str = FindLongestString("Ch#" + (i + 1).ToString("D2"), _tempValue[label_index]);
                        else str = FindLongestString("Ch#" + (label_index + 1).ToString("D2"), "0.0℃");

                        rect.Location = new PointF((int)(scaleFactorX * (locX) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width / 2 + margin * 4) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height * 0.9f / 1000f), str);
                        g.DrawString("Ch#" + (label_index + 1).ToString("D2"), _tempFont, _brush, rect, _batnamesf);

                        rect.Location = new PointF((int)(scaleFactorX * (locX) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * rect_width * 4 / 3 / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height * 0.9f / 1000f), str);
                        if (_tempValue[label_index] != null) g.DrawString(_tempValue[label_index], _tempFont, _brush, rect, _batnamesf);
                        else g.DrawString("0.0℃", _tempFont, _brush, rect, _batnamesf);
                        yIndex++;
                    }
                    // Fan
                    margin = 10;
                    locX = 13;
                    locY = 135;
                    rect_width = 60;
                    rect_height = 55; // 110
                    yIndex = 0;
                    for (int i = 0; i < MAX_FAN; i++)
                    {
                        // maint temp str
                        var str = string.Empty;
                        if (_fanValue[i] != null) str = FindLongestString("Fan#" + (i + 1).ToString("D2"), _fanValue[i]);
                        else str = FindLongestString("Fan#" + (i + 1).ToString("D2"), "0");

                        if (i < 6 || i > 11)
                        {
                            if (i == 12) // 우측 팬
                            {
                                locX = 929;
                                locY = 135;
                                rect_width = 60;
                                rect_height = 55; // 110
                                yIndex = 0;
                            }
                            rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * (locY + 122 * yIndex + margin) / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                            g.DrawString("Fan#" + (i + 1).ToString("D2"), _fanFont, _brush, rect, _batnamesf);

                            rect.Location = new PointF((int)(scaleFactorX * (locX) / 1000f), (int)(scaleFactorY * (locY + 122 * yIndex + 40) / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                            if (_fanValue[i] != null)
                            {
                                if (_fanValue[i].CompareTo("Fault") == 0)
                                    g.DrawString(_fanValue[i], _fanFont, _brushR, rect, _batnamesf);
                                else g.DrawString(_fanValue[i], _fanFont, _brush, rect, _batnamesf);
                            }
                            else g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                        }
                        else // 상하단 팬
                        {
                            if (i == 6) // 상단 팬 시작
                            {
                                locX = 280;
                                locY = 10;
                                rect_width = 75; // 150
                                rect_height = 70;
                                yIndex = 0;
                            }
                            else if (i == 9) // 하단 팬 시작
                            {
                                locY = 916;
                                yIndex = 0;
                            }
                            rect.Location = new PointF((int)(scaleFactorX * (locX + 159 * yIndex) / 1000f), (int)(scaleFactorY * locY / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                            g.DrawString("Fan#" + (i + 1).ToString("D2"), _fanFont, _brush, rect, _batnamesf);

                            rect.Location = new PointF((int)(scaleFactorX * (locX + 159 * yIndex + rect_width * 0.9f) / 1000f), (int)(scaleFactorY * locY / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                            if (_fanValue[i] != null)
                            {
                                if (_fanValue[i].CompareTo("Fault") == 0)
                                    g.DrawString(_fanValue[i], _fanFont, _brushR, rect, _batnamesf);
                                else g.DrawString(_fanValue[i], _fanFont, _brush, rect, _batnamesf);
                            }
                            else g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                        }
                        yIndex++;
                    }
                }
                else
                {
                    yIndex = 0;
                    // Temp
                    for (int i = 0; i < MAX_CH; i++)
                    {
                        // box draw 포함
                        if (i == 24)
                        {
                            //locX += 254;
                            locX += 180;

                            //locY = 142;
                            locY = 142;
                            rect_width -= 1;
                            yIndex = 0;
                        }
                        else if (i == 48)
                        {
                            //locX += 253;
                            locX += 180;
                            locY = 142;
                            rect_width -= 1;

                            yIndex = 0;
                        }
                        else if (i == 72)
                        {
                            locX += 180;
                            locY = 142;
                            //rect_width -= 1;

                            yIndex = 0;
                        }

                        // main temp box
                        g.DrawRectangle(penBox, (int)(scaleFactorX * (locX + margin) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f), (int)(scaleFactorX * 163 / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        g.FillRectangle(Brushes.White, (int)(scaleFactorX * (locX + margin) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f), (int)(scaleFactorX * 163 / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        //기존
                        //g.DrawRectangle(penBox, (int)(scaleFactorX * (locX + margin) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f), (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        //g.FillRectangle(Brushes.White, (int)(scaleFactorX * (locX + margin) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f), (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));

                        // small box
                        g.DrawRectangle(penBox_g, (int)(scaleFactorX * (locX + margin * 1.6) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2) / 1000f), (int)(scaleFactorX * s_rect_width / 1000f), (int)(scaleFactorY * (rect_height - margin * 2) / 1000f));
                        g.DrawRectangle(penBox_g, (int)(scaleFactorX * (locX + rect_width - (s_rect_width * 2.8)) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2) / 1000f), (int)(scaleFactorX * s_rect_width / 1000f), (int)(scaleFactorY * (rect_height - margin * 2) / 1000f));
                        //기존
                        //g.DrawRectangle(penBox_g, (int)(scaleFactorX * (locX + margin * 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2) / 1000f), (int)(scaleFactorX * s_rect_width / 1000f), (int)(scaleFactorY * (rect_height - margin * 2) / 1000f));
                        //g.DrawRectangle(penBox_g, (int)(scaleFactorX * (locX + rect_width - s_rect_width) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2) / 1000f), (int)(scaleFactorX * s_rect_width / 1000f), (int)(scaleFactorY * (rect_height - margin * 2) / 1000f));

                        // circle
                        g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + margin * 3) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));
                        g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + rect_width - (s_rect_width * 5) /*+ s_rect_width*/ / 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));
                        //기존
                        //g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + rect_width - s_rect_width + s_rect_width / 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));
                        //g.DrawEllipse(penBox_g, (int)(scaleFactorX * (locX + rect_width - s_rect_width - s_rect_width / 2) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin * 2 + rect_height / 4) / 1000f), (int)(scaleFactorX * c_rect_width / 1000f), (int)(scaleFactorY * c_rect_height / 1000f));

                        // maint temp str
                        var str = string.Empty;
                        if (_tempValue[i] != null) str = FindLongestString("Ch#" + (i + 1).ToString("D2"), _tempValue[i]);
                        else str = FindLongestString("Ch#" + (i + 1).ToString("D2"), "0.0℃");



                        rect.Location = new PointF((int)(scaleFactorX * (locX) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f));

                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width / 2 + margin * 4) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height * 0.9f / 1000f), str);
                        g.DrawString("Ch#" + (i + 1).ToString("D2"), _tempFont, _brush, rect, _batnamesf);




                        rect.Location = new PointF((int)(scaleFactorX * (locX) / 1000f), (int)(scaleFactorY * (locY + yIndex * (rect_height + margin) + margin) / 1000f));

                        rect.Size = new SizeF((int)(scaleFactorX * rect_width * 3.5 / 3 / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height * 0.9f / 1000f), str);
                        if (_tempValue[i] != null) g.DrawString(_tempValue[i], _tempFont, _brush, rect, _batnamesf);
                        else g.DrawString("0.0℃", _tempFont, _brush, rect, _batnamesf);
                        yIndex++;
                    }
                    // Fan
                    margin = 10;
                    locX = 13;
                    locY = 155;
                    rect_width = 60;
                    rect_height = 55; // 110
                    yIndex = 0;
                    for (int i = 0; i < MAX_FAN; i++)
                    {
                        // maint temp str
                        var str = string.Empty;
                        if (_fanValue[i] != null) str = FindLongestString("Fan#" + (i + 1).ToString("D2"), _fanValue[i]);
                        else str = FindLongestString("Fan#" + (i + 1).ToString("D2"), "0");

                        if (i < 6 || i > 11)
                        {
                            if (i == 12) // 우측 팬
                            {
                                locX = 929;
                                locY = 155;
                                rect_width = 60;
                                rect_height = 55; // 110
                                yIndex = 0;
                            }
                            rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * (locY + 122 * yIndex + margin) / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                            g.DrawString("Fan#" + (i + 1).ToString("D2"), _fanFont, _brush, rect, _batnamesf);

                            rect.Location = new PointF((int)(scaleFactorX * (locX) / 1000f), (int)(scaleFactorY * (locY + 122 * yIndex + 40) / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                            if (_fanValue[i] != null)
                            {
                                if (_fanValue[i].CompareTo("Fault") == 0)
                                    g.DrawString(_fanValue[i], _fanFont, _brushR, rect, _batnamesf);
                                else g.DrawString(_fanValue[i], _fanFont, _brush, rect, _batnamesf);
                            }
                            else g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                        }
                        else // 상하단 팬
                        {
                            if (i == 6) // 상단 팬 시작
                            {
                                locX = 280;
                                locY = 15;
                                rect_width = 75; // 150
                                rect_height = 70;
                                yIndex = 0;
                            }
                            else if (i == 9) // 하단 팬 시작
                            {
                                locY = 921;
                                yIndex = 0;
                            }
                            rect.Location = new PointF((int)(scaleFactorX * (locX + 159 * yIndex) / 1000f), (int)(scaleFactorY * locY / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                            g.DrawString("Fan#" + (i + 1).ToString("D2"), _fanFont, _brush, rect, _batnamesf);

                            rect.Location = new PointF((int)(scaleFactorX * (locX + 159 * yIndex + rect_width * 0.9f) / 1000f), (int)(scaleFactorY * locY / 1000f));
                            rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                            _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                            if (_fanValue[i] != null)
                            {
                                if (_fanValue[i].CompareTo("Fault") == 0)
                                    g.DrawString(_fanValue[i], _fanFont, _brushR, rect, _batnamesf);
                                else g.DrawString(_fanValue[i], _fanFont, _brush, rect, _batnamesf);
                            }
                            else g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                        }
                        yIndex++;
                    }
                }

                g.DrawString("MIN : " + temp_min + "\nMAX : " + temp_max + "\nAVG : " + temp_avg, _tempFont, _brush, 0, 0);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Battery Fan Temp Control Paint Exception(" + ex.Message + ")");
            }
            finally
            {
                _tempFont.Dispose();
                _tempFont = null;

                _fanFont.Dispose();
                _fanFont = null;

                _brush.Dispose();
                _brush = null;

                _brushR.Dispose();
                _brushR = null;

                _batnamesf.Dispose();
                _batnamesf = null;

                penBox.Dispose();
                penBox = null;

                penBox_g.Dispose();
                penBox_g = null;
            }
        }
        #endregion
    }
}
