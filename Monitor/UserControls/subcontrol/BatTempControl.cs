using Monitor.userclass;
using System.Drawing;
using System.Windows.Forms;

namespace Monitor.UserControls.subcontrol
{
    public partial class BatTempControl : UserControl
    {
        private BatInfo[] bat = new BatInfo[GlobalClass.MAX_CHANNEL];
        private FanInfo[] fan = new FanInfo[GlobalClass.MAX_FAN];

        public BatInfo[] Bat
        {
            set
            {
                bat = value;
                Invalidate();
            }
        }
        public FanInfo[] Fan
        {
            set
            {
                fan = value;
                Invalidate();
            }
        }

        private string time = string.Empty;
        public string Time
        {
            set
            {
                time = value;
            }
        }
        private StringFormat _batnamesf = new StringFormat();
        public BatTempControl()
        {
            InitializeComponent();
            _batnamesf.LineAlignment = StringAlignment.Center;
            _batnamesf.Alignment = StringAlignment.Center;
            this.SetStyle(ControlStyles.DoubleBuffer, true);
            //this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            //this.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }

        private void BatDraw(PaintEventArgs pe, int x, int y, int w, int h, int num, string name, bool sel)
        {
            Pen _penbox = new Pen(GlobalClass.COLOR_SUBBANNER);
            SolidBrush _brushsts = new SolidBrush(GlobalClass.COLOR_NORMAL);
            SolidBrush _brush = new SolidBrush(Color.Black);
            //SolidBrush _brushsel = new SolidBrush(SystemColors.);
            Pen _penselect = new Pen(SystemColors.HotTrack);// Color.FromArgb(100, 100, 100));
            try
            {
                _penselect.Width = 2;
                /*
                switch (state)
                {
                    case BoxState.NORMAL:
                        _brushsts = new SolidBrush(GlobalClass.COLOR_NORMAL);
                        break;
                    case BoxState.STOP:
                        _brushsts = new SolidBrush(GlobalClass.COLOR_STOP);
                        break;
                    case BoxState.WARNING:
                        _brushsts = new SolidBrush(GlobalClass.COLOR_WARNING);
                        break;
                    case BoxState.IDLE:
                        _brushsts = new SolidBrush(GlobalClass.COLOR_IDLE);
                        break;
                    default:
                        _brushsts = new SolidBrush(GlobalClass.COLOR_NORMAL);
                        break;
                }*/
                var width = pe.Graphics.MeasureString(name, this.Font);
                pe.Graphics.DrawRectangle(_penbox, x, y, w, width.Height);
                pe.Graphics.DrawRectangle(_penbox, x + 3, y + 3, 10, width.Height - 6);
                pe.Graphics.DrawRectangle(_penbox, x + w - 13, y + 3, 10, width.Height - 6);
                //pe.Graphics.DrawRectangle(_penbox, x + w - 13, y+width.Height-12, 10, width.Height - 6);

                if (sel)
                {
                    //pe.Graphics.DrawRectangle(_penselect, x, y, w, h);
                    //pe.Graphics.DrawString(name, this.Font, _brushsel, x + (w / 2) - (width.Width / 2), y + ((float)width.Height / 2), _boxnamesf);
                }

                pe.Graphics.DrawString(num.ToString("D2"), this.Font, _brush, x + 23, y + ((float)width.Height / 2), _batnamesf);
                //pe.Graphics.DrawString(name, this.Font, _brush, x + (w / 2) - (width.Width / 2), y + ((float)width.Height / 2), _batnamesf);
                // 23.03.08 right shift
                pe.Graphics.DrawString(name, this.Font, _brush, x + (w / 2) + 10, y + ((float)width.Height / 2), _batnamesf);
            }
            catch { }
            finally
            {
                _brushsts.Dispose();
                _brush.Dispose();
                _penselect.Dispose();
                //_brushsel.Dispose();
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Pen _penbox = new Pen(Color.Black);
            SolidBrush _brush = new SolidBrush(Color.Black);
            //try
            {
                int outbox = 25;
                int innerbox = 30;
                int margin = 15;
                //int yst = margin + (innerbox * 3);
                int yst = margin + (innerbox * 2);
                int x = margin + innerbox, y = yst, w, h;
                int col = 3;
                int row = 24;
                h = ((pe.ClipRectangle.Height - (innerbox * 4)) - (row * margin)) / row;
                w = ((pe.ClipRectangle.Width - (innerbox * 2) - margin) - (col * margin)) / col;

                //pe.Graphics.DrawRectangle(_penbox, x + (((w / 8) * 3) + ((w / 8) / 2)), 0, (w / 8), outbox / 2); //top box 1
                //pe.Graphics.DrawRectangle(_penbox, x + ((w / 8) * 3), outbox / 2, (w / 8) * 2, outbox / 2); // bottom box 1
                pe.Graphics.DrawRectangle(_penbox, x + (((w / 4) * 3) + ((w / 8) / 2)), 0, (w / 8), outbox / 2); //top box 1
                pe.Graphics.DrawRectangle(_penbox, x + ((w / 4) * 3), outbox / 2, (w / 8) * 2, outbox / 2); // bottom box 1

                pe.Graphics.DrawRectangle(_penbox, x + (margin + w) + (((w / 8) * 3) + ((w / 8) / 2)), 0, (w / 8), outbox / 2); //top box 2
                pe.Graphics.DrawRectangle(_penbox, x + (margin + w) + ((w / 8) * 3), outbox / 2, (w / 8) * 2, outbox / 2); // bottom box 2

                //pe.Graphics.DrawRectangle(_penbox, x + ((margin + w) * 2) + (((w / 8) * 3) + ((w / 8) / 2)), 0, (w / 8), outbox / 2); //top box 3
                //pe.Graphics.DrawRectangle(_penbox, x + ((margin + w) * 2) + ((w / 8) * 3), outbox / 2, (w / 8) * 2, outbox / 2); // bottom box 3
                pe.Graphics.DrawRectangle(_penbox, x + ((margin + w) * 2) + (((w / 48) * 3) + ((w / 8) / 2)), 0, (w / 8), outbox / 2); //top box 3
                pe.Graphics.DrawRectangle(_penbox, x + ((margin + w) * 2) + ((w / 48) * 3), outbox / 2, (w / 8) * 2, outbox / 2); // bottom box 3

                x = ((margin + w) * 2) + (innerbox) + margin;

                pe.Graphics.DrawRectangle(_penbox, innerbox * 15 / 2, innerbox, pe.ClipRectangle.Width - (innerbox * 2) * 15 / 2, pe.ClipRectangle.Height - (innerbox * 2)); // main(inner)
                pe.Graphics.DrawRectangle(_penbox, outbox * 17 / 2, outbox, pe.ClipRectangle.Width - (outbox * 2) * 17 / 2, pe.ClipRectangle.Height - (outbox * 2)); // main(out)

                var width = pe.Graphics.MeasureString(time, this.Font);
                pe.Graphics.DrawString(time, this.Font, _brush, x - (margin + w) + (w / 2) - (width.Width / 2), innerbox + width.Height, _batnamesf);


                int out_x = outbox * 17 / 2;

                //int fan_index = 18;
                int fan_index = 15; // 23.04.19 외부 FAN 개수 변경
                int temp_index = 1;
                int sub_fan_index = 0;
                int main_fan_index = 4;
                int xx = x + margin * 10, yy = y;
                int bat_x = 0;
                int bat_w = 0;

                int bat_temp_index = 49;

                for (int i = 1; i <= (col * row); i++)
                {
                    //if (SettingInfoClass.UnitTemp == PROGRAM_UNIT.mV)
                        //BatDraw(pe, xx * 3 / 4, yy, w * 2 / 5, h, i, bat[i - 1].temp + "℃", false);
                        BatDraw(pe, xx * 3 / 4, yy, w * 2 / 5, h, bat_temp_index, bat[bat_temp_index - 1].temp + "℃", false);
                    //else
                        //BatDraw(pe, xx * 3 / 4, yy, w * 2 / 5, h, i, bat[i - 1].temp + "℉", false);
                        //BatDraw(pe, xx * 3 / 4, yy, w * 2 / 5, h, bat_temp_index, bat[bat_temp_index - 1].temp + "℉", false);

                    bat_temp_index++;

                    if ((i % 24) == 0)
                    {
                        xx -= (margin + w) * 3 / 4;
                        yy = yst;
                        sub_fan_index = 0;
                        main_fan_index -= 1;
                        fan_index -= 12;

                        bat_temp_index -= (24 + i);
                        if (bat_temp_index < 0) bat_temp_index = 1;
                    }
                    else
                    {
                        yy += (h + margin);
                    }
                    bat_x = xx * 3 / 4;
                    bat_w = w * 2 / 5;
                    ///*
                    // fan(18EA in box)
                    if (i == 1)
                    {
                        int first_y = yy - (h + margin);
                        //FanDraw(pe, x, first_y, w * 2 / 3, h, fan_index, fan[fan_index].step + " step", false);
                        // fan[fan_index].step  부분이 반대로 들어감 -> reverse 필요  fan_index 18 부터 ++ 증가 후 다음 열(<<) 이동 시 -12
                        //FanDraw(pe, xx * 4 / 5 + 160 - (w / 4), first_y, w / 2, h, sub_fan_index, fan[fan_index].step + " step", false, main_fan_index);
                        FanDraw(pe, bat_x + bat_w + 5, first_y, w * 2 / 5, h, sub_fan_index, fan[fan_index].step, false, main_fan_index, fan[fan_index].fault, false);

                        fan_index++;
                        sub_fan_index++;
                    }
                    else if (((i % 4) == 0) && (i != (col * row)))
                    {
                        //FanDraw(pe, x, y, w / 2, h, fan_index, fan[fan_index].step + " step", false);
                        //FanDraw(pe, xx * 4 / 5 + 160 - (w / 4), yy, w / 2, h, sub_fan_index, fan[fan_index].step + " step", false, main_fan_index);
                        FanDraw(pe, bat_x + bat_w + 5, yy, w * 2 / 5, h, sub_fan_index, fan[fan_index].step, false, main_fan_index, fan[fan_index].fault, false);
                        fan_index++;
                        sub_fan_index++;
                    }
                    //*/
                }

                fan_index = 0;
                main_fan_index = 1;
                sub_fan_index = 0;
                xx = out_x - (w * 1 / 5);
                yy = y;
                int system_x = out_x - (w * 41 / 100);
                for (int i = 1; i <= 12; i++)
                {
                    // 23.04.19 외부 FAN 개수 변경 12-> 6, FAN 1개당 온도센서 2개로 변경
                    //FanDraw(pe, xx, yy, w * 2 / 5, h, sub_fan_index, fan[fan_index].step, false, main_fan_index);
                    if (i % 2 != 0)
                    {
                        FanDraw(pe, xx, yy, w * 2 / 5, h, sub_fan_index, fan[fan_index].step, false, main_fan_index, fan[fan_index].fault, true);
                        fan_index++;
                        sub_fan_index++;
                    }


                    // 23.03.23 외부온도센서 추가(12개)
                    // 23.12.03 외부온도센서 12-> 6개(앞에 6개만 사용)
                    if (i < 7)
                    //if (i < 4)
                    {
                        if (i % 2 != 0)
                        {
                            //if (SettingInfoClass.UnitTemp == PROGRAM_UNIT.mV)
                                BatDraw(pe, system_x, yy + (h + margin) * 4, w * 37 / 100, h, temp_index, bat[temp_index - 1].system_temp + "℃", false);
                            //else
                            //    BatDraw(pe, system_x, yy + (h + margin) * 4, w * 37 / 100, h, temp_index, bat[temp_index - 1].system_temp + "℉", false);
                            temp_index++;
                        }
                        //else
                        //{
                        //    if (SettingInfoClass.Celsius_Fahrenheit == (int)TempType.Celsius)
                        //        BatDraw(pe, system_x, yy + (h + margin + 3), w * 37 / 100, h, i, bat[i - 1].system_temp + "℃", false);
                        //    else
                        //        BatDraw(pe, system_x, yy + (h + margin + 3), w * 37 / 100, h, i, bat[i - 1].system_temp + "℉", false);
                        //}

                    }
                    else
                    {
                        if (i % 2 != 0)
                        {
                            //if (SettingInfoClass.UnitTemp == PROGRAM_UNIT.mV)
                                BatDraw(pe, xx, yy + (h + margin) * 4, w * 37 / 100, h, temp_index, bat[temp_index - 1].system_temp + "℃", false); // x만 변경하면 됨
                            //else
                            //    BatDraw(pe, xx, yy + (h + margin) * 4, w * 37 / 100, h, temp_index, bat[temp_index - 1].system_temp + "℉", false);
                            temp_index++;
                        }
                        //else
                        //{
                        //    if (SettingInfoClass.Celsius_Fahrenheit == (int)TempType.Celsius)
                        //        BatDraw(pe, xx, yy + (h + margin + 3), w * 37 / 100, h, i, bat[i - 1].system_temp + "℃", false); // x만 변경하면 됨
                        //    else
                        //        BatDraw(pe, xx, yy + (h + margin + 3), w * 37 / 100, h, i, bat[i - 1].system_temp + "℉", false);
                        //}


                    }

                    if ((i % 6) == 0)
                    {
                        fan_index += 18;
                        main_fan_index += 4;
                        sub_fan_index = 0;

                        xx = out_x + (pe.ClipRectangle.Width - (outbox * 2) * 17 / 2) + 10;// + (w * 1 / 5);
                        yy = y;
                    }
                    else
                    {
                        yy += (h + margin) * 4; //유지
                    }


                }
            }
            //catch { }
            //finally
            {
                _brush.Dispose();
                _penbox.Dispose();
            }
        }

        private void FanDraw(PaintEventArgs pe, int x, int y, int w, int h, int num, string name, bool sel, int main_num, string sub_name, bool ambient)
        {
            ///*
            Pen _penbox = new Pen(GlobalClass.COLOR_SUBBANNER);
            SolidBrush _brushsts = new SolidBrush(GlobalClass.COLOR_NORMAL);
            SolidBrush _brush = new SolidBrush(Color.Black);
            //SolidBrush _brushsel = new SolidBrush(SystemColors.);
            Pen _penselect = new Pen(SystemColors.HotTrack);// Color.FromArgb(100, 100, 100));
            try
            {
                _penselect.Width = 2;
                var width = pe.Graphics.MeasureString(name, this.Font);

                //pe.Graphics.DrawRectangle(_penbox, x + w + 20, y, w / 2, width.Height * 3);
                //float xx = x + w + 10;
                float xx = x;
                float yy = y;
                float ww = w * 2 / 5;
                //float hh = width.Height * 5 / 2; //원본
                float hh = width.Height * 7 / 2;
                //pe.Graphics.DrawRectangle(_penbox, x + w + 10, y, w / 2, width.Height * 5/2);
                pe.Graphics.DrawRectangle(_penbox, xx, yy, ww, hh);


                //pe.Graphics.DrawRectangle(_penbox, x, y, w, width.Height);
                //pe.Graphics.DrawRectangle(_penbox, x + 3, y + 3, 10, width.Height - 6);
                //pe.Graphics.DrawRectangle(_penbox, x + w - 13, y + 3, 10, width.Height - 6);

                switch (name)
                {
                    case "Fault":
                        _brush = new SolidBrush(Color.Red);
                        break;
                    default:
                        _brush = new SolidBrush(Color.Black);
                        break;
                }


                //pe.Graphics.DrawString((num+1).ToString("D2"), this.Font, _brush, x + 16 + 3, y + ((float)width.Height / 2), _batnamesf);
                if (ambient)
                {
                    pe.Graphics.DrawString(string.Format("{0}-{1}", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y + ((float)hh / 4), _batnamesf);
                    if (num == 0)
                    {
                        if (main_num == 1) pe.Graphics.DrawString(string.Format("AG#1", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y - ((float)hh / 4), _batnamesf);
                        else pe.Graphics.DrawString(string.Format("AG#2", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y - ((float)hh / 4), _batnamesf);
                    }
                }
                else
                {
                    pe.Graphics.DrawString(string.Format("{0}-{1}", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y + ((float)hh / 4), _batnamesf);

                    if (num == 0)
                    {
                        if (main_num == 2) pe.Graphics.DrawString(string.Format("BG#1", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y - ((float)hh / 4), _batnamesf);
                        else if (main_num == 3) pe.Graphics.DrawString(string.Format("BG#2", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y - ((float)hh / 4), _batnamesf);
                        else pe.Graphics.DrawString(string.Format("BG#3", main_num, (num + 1)), this.Font, _brush, xx + (ww / 2), y - ((float)hh / 4), _batnamesf);
                    }
                }
                //pe.Graphics.DrawRectangle(_penbox, xx+3, y + ((float)hh /2)+3, ww-6, ((float)hh / 2) - 6); // 원본
                //pe.Graphics.DrawString(name, this.Font, _brush, xx + (ww / 2), y + hh - (this.Font.Height / 2) - 3, _batnamesf); // 원본
                // fan step
                pe.Graphics.DrawRectangle(_penbox, xx + 3, y + ((float)hh * 45 / 100) - 3, ww - 6, ((float)hh / 4));
                pe.Graphics.DrawString(name, this.Font, _brush, xx + (ww / 2), y + hh - (this.Font.Height * 17 / 10), _batnamesf);
                // fan fault
                pe.Graphics.DrawRectangle(_penbox, xx + 3, y + ((float)hh * 75 / 100) - 3, ww - 6, ((float)hh / 4));
                pe.Graphics.DrawString(sub_name, this.Font, _brush, xx + (ww / 2), y + hh - (this.Font.Height / 2), _batnamesf);
                // 23.03.08 right shift
                //pe.Graphics.DrawString(name, this.Font, _brush, x + (w / 2) - (width.Width / 4), y + ((float)width.Height / 2), _batnamesf);
            }
            catch { }
            finally
            {
                _brushsts.Dispose();
                _brush.Dispose();
                _penselect.Dispose();
                //_brushsel.Dispose();
            }
            //*/
        }
    }
}
