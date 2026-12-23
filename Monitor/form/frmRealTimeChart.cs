using Monitor.userclass;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ScottPlot.Plottables;
using System.Reflection;
using System.Linq;
using ScottPlot;

namespace Monitor.form
{
    public partial class frmRealTimeChart : Form
    {

        ScottPlot.WinForms.FormsPlotGL[] Plot = new ScottPlot.WinForms.FormsPlotGL[4];
        readonly ScottPlot.Plottables.DataStreamer[,] Streamer;

        Queue<int> TimeRange = new Queue<int>();
        int sel = 0;

        UserControls.ColorCheckedListBox colorCheckedListBox1;

        public struct RealDataset
        {
            public List<double> voltage;
            public List<double> current; // password는 보안해서 저장
            public List<double> capacity;
            public List<double> temperature;
        }

        RealDataset[] RealDatas = new RealDataset[GlobalClass.MAX_CHANNEL];
        readonly System.Windows.Forms.Timer AddNewDataTimer = new System.Windows.Forms.Timer() { Interval = 100, Enabled = true };
        readonly System.Windows.Forms.Timer UpdatePlotTimer = new System.Windows.Forms.Timer() { Interval = 50, Enabled = true };

        readonly ScottPlot.DataGenerators.RandomWalker Walker1 = new ScottPlot.DataGenerators.RandomWalker(0);

        public frmRealTimeChart( int sel)
        {
            InitializeComponent();
            GlobalFunctionClass.DoubleBuffered(tableLayoutPanel2, true);
            //this.sel = GlobalClass.GetChamberIndex();
            this.sel = 0; // 25.09.24 선행기용 0 설정

            this.DoubleBuffered = true;

            colorCheckedListBox1 = new UserControls.ColorCheckedListBox();
            colorCheckedListBox1.SuspendLayout();
            colorCheckedListBox1.CheckOnClick = true;
            colorCheckedListBox1.Dock = DockStyle.Fill;
            colorCheckedListBox1.FormattingEnabled = true;
            colorCheckedListBox1.Size = new Size(159, 507);
            colorCheckedListBox1.TabIndex = 6;
            tableLayoutPanel1.Controls.Add(colorCheckedListBox1, 0, 1);
            colorCheckedListBox1.MouseUp += new MouseEventHandler(colorCheckedListBox1_MouseUp);
            colorCheckedListBox1.ResumeLayout();

            Streamer = new DataStreamer[4,GlobalClass.MAX_CHANNEL];
            
            for (int k = 0; k < Plot.Length; k++)
            {
                Plot[k] = new ScottPlot.WinForms.FormsPlotGL() { Dock = DockStyle.Fill };
                //Plot[k].Interaction.Disable();
                //Plot[k].Plot.Axes.ContinuouslyAutoscale = true;

                Plot[k].Plot.Axes.ContinuouslyAutoscale = false;
                
                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                {
                    Streamer[k, i]= Plot[k].Plot.Add.DataStreamer(300);
                    Streamer[k, i].ViewScrollLeft();
                    Streamer[k, i].Color= ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[i].ToArgb());
                    Streamer[k, i].ManageAxisLimits = true;

                    double x = Streamer[k, i].Count;
                    double y = Streamer[k, i].Data.NewestPoint;
                    var marker = Plot[k].Plot.Add.Marker(x, y);
                    marker.Size = 20;
                    marker.Shape = MarkerShape.OpenCircle;
                    marker.Color = ScottPlot.Color.FromARGB((UInt32)Monitor.userclass.GlobalClass.CHART_COLOR[i].ToArgb());
                    marker.LineWidth = 2;
                }
            }

            Plot[0].Plot.Title("Voltage(mv)");
            Plot[0].Plot.Axes.SetLimitsY(-3000, 10000);
            Plot[1].Plot.Title("Current(mA)");
            Plot[1].Plot.Axes.SetLimitsY(120000, 120000);
            Plot[2].Plot.Title("Capacity(mAh)");
            Plot[2].Plot.Axes.SetLimitsY(120000, 120000);

            Plot[3].Plot.Font.Set("Microsoft YaHei");
            Plot[3].Plot.Title("Temperature(℃)");
            Plot[3].Plot.Axes.SetLimitsY(-5, 100);


            AddNewDataTimer.Tick += (s, e) =>
            {
                //if (TimeRange.Count > 0) timerange=TimeRange.Dequeue();
                int count = 1;
                // add data
                var chamber = GlobalClass.Chamber[this.sel].Box.mnt;
                for (int i = 0; i < GlobalClass.MAX_CHANNEL; i++)
                {
                    Streamer[0, i].Add(chamber.ch[i].voltage / 10.0); 
                    Streamer[1, i].Add(chamber.ch[i].current / 10.0);
                    Streamer[2, i].Add(chamber.ch[i].capacity / 10.0);
                    Streamer[3, i].Add(chamber.ch[i].temperature / 10.0);
                }
                labelCount.Text = GlobalFunctionClass.time_t2DateTime(chamber.cur.time).ToString("yyyy-MM-dd HH:mm:ss") + "." + chamber.cur.millitm;
                for (int k = 0; k < Plot.Length; k++)
                {
                    // slide marker to the left
                    Plot[k].Plot.GetPlottables<Marker>()
                    .ToList()
                    .ForEach(m => m.X -= count);

                    // remove off-screen marks
                    Plot[k].Plot.GetPlottables<Marker>()
                        .Where(m => m.X < 0)
                        .ToList()
                        .ForEach(m => Plot[k].Plot.Remove(m));
                }
            };

            // setup a timer to request a render periodically
            UpdatePlotTimer.Tick += (s, e) =>
            {
                for (int k = 0; k < Plot.Length; k++)
                {
                    if (Streamer[k, 0].HasNewData)
                    {
                        //Plot[k].Plot.Title($"Processed {Streamer[k, 0].Data.CountTotal:N0} points");
                        Plot[k].Refresh();
                    }
                }
                //labelCount.Text = $"{Streamer[0, 0].Data.CountTotal:N0} points";
            };

            panel1.Controls.Add(Plot[0]);
            panel2.Controls.Add(Plot[1]);
            panel3.Controls.Add(Plot[2]);
            panel4.Controls.Add(Plot[3]);

            for (int i=0;i<GlobalClass.MAX_CHANNEL;i++)
            {

                colorCheckedListBox1.Items.Add("ch" + (i + 1).ToString());
                colorCheckedListBox1.MakeForeColor(i, GlobalClass.CHART_COLOR[i]);
                colorCheckedListBox1.SetItemChecked(i, true);
            }

            cbAll.Checked = true;

        }

        private void frmRealTimeChart_Load(object sender, EventArgs e)
        {
        }

   

        private void colorCheckedListBox1_MouseUp(object sender, MouseEventArgs e)
        {
            CheckedListBox clb = sender as CheckedListBox;
            
            /*double[] data = ScottPlot.Generate.Sin();
            Plot1.Plot.Add.Signal(data);
            
            Plot1.Refresh();*/

            for (int i = 0; i < clb.Items.Count; i++)
            {
                if (clb.GetItemChecked(i))
                {
                    Streamer[0, i].IsVisible = true;
                    Streamer[1, i].IsVisible = true;
                    Streamer[2, i].IsVisible = true;
                    Streamer[3, i].IsVisible = true;
                }
                else
                {
                    Streamer[0, i].IsVisible = false;
                    Streamer[1, i].IsVisible = false;
                    Streamer[2, i].IsVisible = false;
                    Streamer[3, i].IsVisible = false;
                }
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        private void chart1_MouseClick(object sender, MouseEventArgs e)
        {
#if false
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    chart1.SuspendLayout();
                    if (((((Chart)sender).Width / 2) > e.Location.X))
                    {
                        if ((((Chart)sender).Height / 2) > e.Location.Y)
                        {
                            chart1.ChartAreas[0].AxisY.ScaleView.ZoomReset(0);
                            chart1.ChartAreas[0].AxisX.ScaleView.ZoomReset(0);
                        }
                        else
                        {
                            chart1.ChartAreas[1].AxisY.ScaleView.ZoomReset(0);
                            chart1.ChartAreas[1].AxisX.ScaleView.ZoomReset(0);
                        }
                    }
                    else
                    {
                        if ((((Chart)sender).Height / 2) > e.Location.Y)
                        {
                            chart1.ChartAreas[2].AxisY.ScaleView.ZoomReset(0);
                            chart1.ChartAreas[2].AxisX.ScaleView.ZoomReset(0);
                        }
                        else
                        {
                            chart1.ChartAreas[3].AxisY.ScaleView.ZoomReset(0);
                            chart1.ChartAreas[3].AxisX.ScaleView.ZoomReset(0);
                        }
                    }
                    chart1.ResumeLayout();
                }
                catch { }
            }
#endif
        }

        private void chart1_MouseLeave(object sender, EventArgs e)
        {
            ((Chart)sender).ChartAreas[0].CursorX.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[0].CursorY.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[1].CursorX.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[1].CursorY.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[2].CursorX.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[2].CursorY.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[3].CursorX.LineDashStyle = ChartDashStyle.NotSet;
            ((Chart)sender).ChartAreas[3].CursorY.LineDashStyle = ChartDashStyle.NotSet;
        }

        private void cbAll_CheckedChanged(object sender, EventArgs e)
        {
            bool check = false;
            check = ((CheckBox)sender).Checked;
            for (int i = 0; i < colorCheckedListBox1.Items.Count; i++)
            {
                colorCheckedListBox1.SetItemChecked(i, check);
                if (check)
                {
                    Streamer[0, i].IsVisible = true;
                    Streamer[1, i].IsVisible = true;
                    Streamer[2, i].IsVisible = true;
                    Streamer[3, i].IsVisible = true;
                }
                else
                {
                    Streamer[0, i].IsVisible = false;
                    Streamer[1, i].IsVisible = false;
                    Streamer[2, i].IsVisible = false;
                    Streamer[3, i].IsVisible = false;
                }
            }

        }

        private void rbTime1_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                switch (((RadioButton)sender).Text)
                {
                    case "5 minute":
                        TimeRange.Enqueue(300);
                        break;
                    case "1 minute":
                        TimeRange.Enqueue(60);
                        break;
                    case "30 second":
                        TimeRange.Enqueue(30);
                        break;
                    case "10 second":
                        TimeRange.Enqueue(10);
                        break;
                }
            }
        }

        private void frmRealTimeChart_FormClosed(object sender, FormClosedEventArgs e)
        {
#if false
            TimeRange.Enqueue(0);
            ChartDrawEnd = true;
            TimeThread.Abort();
            chart1.Series.Clear();
#endif
        }

        private void cbDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            bool check = false;
            check = ((CheckBox)sender).Checked;
            if (check)
            {
                Plot[0].BackColor = System.Drawing.Color.Gray;
                Plot[1].BackColor = System.Drawing.Color.Gray;
                Plot[2].BackColor = System.Drawing.Color.Gray;
                Plot[3].BackColor = System.Drawing.Color.Gray;
                colorCheckedListBox1.BackColor = System.Drawing.Color.Gray;
            }
            else
            {
                Plot[0].BackColor = System.Drawing.Color.White;
                Plot[1].BackColor = System.Drawing.Color.White;
                Plot[2].BackColor = System.Drawing.Color.White;
                Plot[3].BackColor = System.Drawing.Color.White;
                colorCheckedListBox1.BackColor = System.Drawing.Color.White;
            }
        }
    }
}
