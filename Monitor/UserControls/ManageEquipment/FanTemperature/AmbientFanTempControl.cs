using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Monitor.UserControls.ManageEquipment.FanTemperature
{
    public partial class AmbientFanTempControl : UserControl
    {
        private const int MAX_CH = 6;
        private const int MAX_FAN = 8;
        private const int MAX_FAN_FA2 = 6;

        private eMODE currentmode = eMODE.AMBIENT_TEMP_FAN_FA3;
        //private eMODE currentmode = eMODE.AMBIENT_TEMP_FAN_FA2;

        private string[] _tempValue = new string[MAX_CH];
        private string[] _fanValue = new string[MAX_FAN];
        private bool _ambientPLCFan = false;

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


        private string temp_water_in = string.Empty;
        public string Temp_Water_In
        {
            set
            {
                temp_water_in = value;
            }
        }

        private string temp_water_out = string.Empty;
        public string Temp_Water_Out
        {
            set
            {
                temp_water_out = value;
            }
        }

        public enum eMODE : int
        {
            AMBIENT_TEMP_FAN_FA3,
            AMBIENT_TEMP_FAN_FA2
        }

        public AmbientFanTempControl()
        {
            InitializeComponent();

            Pb_DoubleBuffered(pbAmbientFanTempGraphic, true);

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

        #region Properties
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
                    case eMODE.AMBIENT_TEMP_FAN_FA3:
                        pbAmbientFanTempGraphic.Image = Properties.Resources.Ambient_Temp_Fan;
                        break;
                    case eMODE.AMBIENT_TEMP_FAN_FA2:
                        pbAmbientFanTempGraphic.Image = Properties.Resources.Ambient_Temp_Fan_FA2;
                        break;
                }
            }
        }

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
                pbAmbientFanTempGraphic.Invalidate();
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
                pbAmbientFanTempGraphic.Invalidate();
            }
        }

        [Category("Properties"), Description("Fan Value")]
        public bool AmbientPLCFanValue
        {
            get
            {
                return _ambientPLCFan;
            }
            set
            {
                _ambientPLCFan = value;
                pbAmbientFanTempGraphic.Invalidate();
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

        private void pbAmbientFanTempGraphic_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            float scaleFactor = Math.Min((float)pbAmbientFanTempGraphic.Width / pbAmbientFanTempGraphic.Image.Width,
                                             (float)pbAmbientFanTempGraphic.Height / pbAmbientFanTempGraphic.Image.Height);
            
            float scaleFactorX = pbAmbientFanTempGraphic.Size.Width;
            float scaleFactorY = pbAmbientFanTempGraphic.Size.Height;

            Font _tempFont = new Font(this.Font.FontFamily, 10 * scaleFactor, FontStyle.Bold);
            Font _fanFont = new Font(this.Font.FontFamily, 10 * scaleFactor, FontStyle.Bold);
            SolidBrush _brush = new SolidBrush(Color.Black);
            SolidBrush _brushR = new SolidBrush(Color.Red);
            StringFormat _batnamesf = new StringFormat();
            _batnamesf.LineAlignment = StringAlignment.Center;
            _batnamesf.Alignment = StringAlignment.Center;

            int yIndex = 0;
            int locX = 37;
            int locY = 182;
            int rect_width = 72;
            int rect_height = 37;
            RectangleF rect = new RectangleF(locX, locY, rect_width, rect_height);
            try
            {
                if (currentmode == eMODE.AMBIENT_TEMP_FAN_FA3) // FA3
                {
                    // Temp
                    for (int i = 0; i < MAX_CH; i++)
                    {
                        switch (i)
                        {
                            case 1:
                                locX = 151;
                                locY = 118;
                                break;
                            case 2:
                                locX = 273;
                                locY = 55;
                                break;
                            case 3:
                                locX = 591;
                                locY = 889;
                                break;
                            case 4:
                                locX = 711;
                                locY = 825;
                                break;
                            case 5:
                                locX = 833;
                                locY = 757;
                                break;
                        }
                        // maint temp str
                        var str = string.Empty;
                        if (_tempValue[i] != null) str = FindLongestString("Ch#" + (i + 1).ToString(), _tempValue[i]);
                        else str = FindLongestString("Ch#" + (i + 1).ToString(), "0.0℃");

                        rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * locY / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width * 0.9f) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width * 0.7f / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                        g.DrawString("Ch#" + (i + 1).ToString(), _tempFont, _brush, rect, _batnamesf);

                        rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * locY / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width * 2.8f) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width * 0.7f / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                        if (_tempValue[i] != null) g.DrawString(_tempValue[i], _tempFont, _brush, rect, _batnamesf);
                        else g.DrawString("0.0℃", _tempFont, _brush, rect, _batnamesf);
                    }

                    g.DrawString("MIN : "+ temp_min+ "\nMAX : " + temp_max+ "\nAVG : " + temp_avg + "\n2F Ambient Temp IN : " + temp_water_in + "\n2F Ambient Temp OUT : " + temp_water_out, _tempFont, _brush, 0, 0);

                    //locX = 554;
                    //locY = 6;
                    locX = 849;
                    locY = 163;
                    // Fan
                    rect_width = 55;
                    rect_height = 52;
                    int sbcFanIndex = 0;
                    for (int i = 0; i < MAX_FAN; i++)
                    {
                        if (i == 4)
                        {
                            //locX = 9;
                            //locY = 773;
                            locX = 304;
                            locY = 931;
                            yIndex = 0;
                        }
                        // 24.09.09 i = 3, 7은 PLC 제어(Ambient Fan#4, #8), 분류해서 값 대입 - yth 
                        var str = string.Empty;

                        if (i == 3 || i == 7) // PLC control Fan
                        {
                            // 24.09.19 PLC 제어 ambient fan status 추가 - yth
                            if (_ambientPLCFan) str = FindLongestString("Fan#" + (i + 1).ToString(), "100");
                            else str = FindLongestString("Fan#" + (i + 1).ToString(), "0");
                        }
                        else // SBC control Fan
                        {
                            if (_fanValue[sbcFanIndex] != null) str = FindLongestString("Fan#" + (i + 1).ToString(), _fanValue[sbcFanIndex]);
                            else str = FindLongestString("Fan#" + (i + 1).ToString(), "0");
                        }

                        // 24.09.09 Fan 1~8 순서 변경 - Left 기준 - yth
                        rect.Location = new PointF((int)(scaleFactorX * (locX - 98 * yIndex) / 1000f), (int)(scaleFactorY * (locY - 52 * yIndex) / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                        g.DrawString("Fan#" + (i + 1).ToString(), _fanFont, _brush, rect, _batnamesf);

                        rect.Location = new PointF((int)(scaleFactorX * (locX + rect_width * 0.85f - 98 * yIndex) / 1000f), (int)(scaleFactorY * (locY - 52 * yIndex) / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                        if (i == 3 || i == 7) // PLC control Fan
                        {
                            g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                        }
                        else
                        {
                            if (_fanValue[sbcFanIndex] != null)
                            {
                                if (_fanValue[sbcFanIndex].CompareTo("Fault") == 0)
                                    g.DrawString(_fanValue[sbcFanIndex], _fanFont, _brushR, rect, _batnamesf);
                                else g.DrawString(_fanValue[sbcFanIndex], _fanFont, _brush, rect, _batnamesf);
                            }
                            else g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                            sbcFanIndex++;
                        }
                        
                        yIndex++;
                    }
                }
                else // FA2
                {
                    // 24.07.02 현재 FA2 Fan 입체도면 없음, 추후 추가 시 라벨 위치 수정 필요
                    rect_width = 72;
                    rect_height = 45;
                    // Temp
                    for (int i = 0; i < MAX_CH; i++)
                    {
                        switch (i)
                        {
                            case 0:
                                locX = 764;
                                locY = 816;
                                break;
                            case 1:
                                locX = 620;
                                locY = 860;
                                break;
                            case 2:
                                locX = 476;
                                locY = 905;
                                break;
                            case 3:
                                locX = 386;
                                locY = 44;
                                break;
                            case 4:
                                locX = 241;
                                locY = 88;
                                break;
                            case 5:
                                locX = 98;
                                locY = 132;
                                break;
                        }
                        // maint temp str
                        var str = string.Empty;
                        if (_tempValue[i] != null) str = FindLongestString("Ch#" + (i + 1).ToString(), _tempValue[i]);
                        else str = FindLongestString("Ch#" + (i + 1).ToString(), "0.0℃");

                        rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * locY / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width * 0.9f) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width * 0.7f / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                        g.DrawString("Ch#" + (i + 1).ToString(), _tempFont, _brush, rect, _batnamesf);

                        rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * locY / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width * 2.8f) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _tempFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width * 0.7f / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);
                        if (_tempValue[i] != null) g.DrawString(_tempValue[i], _tempFont, _brush, rect, _batnamesf);
                        else g.DrawString("0.0℃", _tempFont, _brush, rect, _batnamesf);
                    }

                    // Fan
                    rect_width = 55;
                    rect_height = 52;
                    for (int i = 0; i < MAX_FAN_FA2; i++)
                    {
                        switch (i)
                        {
                            case 0:
                                locX = 819;
                                locY = 198;
                                break;
                            case 1:
                                locX = 700;
                                locY = 141;
                                break;
                            case 2:
                                locX = 580;
                                locY = 82;
                                break;
                            case 3:
                                locX = 272;
                                locY = 818;
                                break;
                            case 4:
                                locX = 153;
                                locY = 761;
                                break;
                            case 5:
                                locX = 33;
                                locY = 702;
                                break;
                        }
                        var str = string.Empty;
                        if (_fanValue[i] != null) str = FindLongestString("Fan#" + (i + 1).ToString(), _fanValue[i]);
                        else str = FindLongestString("Fan#" + (i + 1).ToString(), "0");

                        rect.Location = new PointF((int)(scaleFactorX * locX  / 1000f), (int)(scaleFactorY * locY / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                        g.DrawString("Fan#" + (i + 1).ToString(), _fanFont, _brush, rect, _batnamesf);

                        rect.Location = new PointF((int)(scaleFactorX * locX / 1000f), (int)(scaleFactorY * locY / 1000f));
                        rect.Size = new SizeF((int)(scaleFactorX * (rect_width * 2.8f) / 1000f), (int)(scaleFactorY * rect_height / 1000f));
                        _fanFont = AutoFontSize(g, this.Font, (int)(scaleFactorX * rect_width / 1000f), (int)(scaleFactorY * rect_height / 1000f), str);

                        if (_fanValue[i] != null)
                        {
                            if (_fanValue[i].CompareTo("Fault") == 0)
                                g.DrawString(_fanValue[i], _fanFont, _brushR, rect, _batnamesf);
                            else g.DrawString(_fanValue[i], _fanFont, _brush, rect, _batnamesf);
                        }
                        else g.DrawString("0", _fanFont, _brush, rect, _batnamesf);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Ambient Fan Temp Control Paint Exception(" + ex.Message + ")");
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
            }

        }
        #endregion
    }
}
