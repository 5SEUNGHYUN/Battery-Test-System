using System.Drawing;
using System.Windows.Forms;

namespace Monitor.UserControls.subcontrol
{
    public partial class MapControl : UserControl
    {
        private PointF _checkpoint;
        public PointF CheckPoint
        {
            get
            {
                return _checkpoint;
            }
            set
            {
                x = value.X;
                y = value.Y;
                this.Invalidate();
            }
        }

        double x = 0, y = 0;

        public MapControl()
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.DoubleBuffer, true);
            //this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            //this.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            SolidBrush _brushbox = new SolidBrush(Color.Red);
            try
            {
                string txt = x.ToString() + "," + y.ToString();
                var width = pe.Graphics.MeasureString(txt, this.Font);
                float dx = (float)(this.Width * x), dy = (float)(this.Height * y);
                pe.Graphics.FillRectangle(_brushbox, dx, dy, 5, 5);
                if (this.Width < (dx + width.Width)) dx = (dx - (width.Width + 10));
                else dx += 10;
                if (this.Height < (dy + width.Height)) dy = (dy - (width.Height));

                pe.Graphics.DrawString(x.ToString() + "," + y.ToString(), this.Font, _brushbox, dx, dy);
            }
            catch { }
            finally
            {
                _brushbox.Dispose();
            }
        }

        bool check = false;
        private void MapControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (check)
            {
                if (e.X < (double)this.Width)
                {
                    if (e.X > 0) x = ((double)e.X / (double)this.Width);
                    else x = 0;
                }
                if (e.Y < (double)this.Height)
                {
                    if (e.Y > 0) y = ((double)e.Y / (double)this.Height);
                    else y = 0;
                }
                Invalidate();
            }
        }

        private void MapControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (!check) check = true;
        }

        private void MapControl_MouseUp(object sender, MouseEventArgs e)
        {
            check = false;
            if (e.X < (double)this.Width)
            {
                if (e.X > 0) x = ((double)e.X / (double)this.Width);
                else x = 0;
                _checkpoint.X = (float)x;
            }
            if (e.Y < (double)this.Height)
            {
                if (e.Y > 0) y = ((double)e.Y / (double)this.Height);
                else y = 0;
                _checkpoint.Y = (float)y;
            }
        }
    }
}
