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

namespace Monitor.UserControls.StageStatus.SubControl
{
    public partial class DmcChuteControl : UserControl
    {
        private Timer timer;
        private float fillPercentage = 1; // 초기값을 1로 설정
        private Button refillButton;
        private Button emptyButton; // 비우기 버튼 추가
        private bool isFilling = true; // 채우기 모드인지 비우기 모드인지 확인

        public DmcChuteControl()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.Paint += new PaintEventHandler(this.OnPaint);

            if (!DesignMode)
            {
                // 타이머 설정
                timer = new Timer();
                timer.Interval = 100; // 100ms마다 타이머 틱
                timer.Tick += new EventHandler(this.OnTimerTick);
                timer.Start();
            }

            // 버튼 추가
            refillButton = new Button();
            refillButton.Text = "Refill";
            refillButton.Location = new Point(150, 50); // 버튼 위치 설정
            refillButton.Click += new EventHandler(this.OnRefillButtonClick);
            this.Controls.Add(refillButton);

            // 비우기 버튼 추가
            emptyButton = new Button();
            emptyButton.Text = "Empty";
            emptyButton.Location = new Point(150, 100); // 버튼 위치 설정
            emptyButton.Click += new EventHandler(this.OnEmptyButtonClick);
            this.Controls.Add(emptyButton);
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 알약 모양 그리기
            int width = 100;
            int height = 200;
            int radius = width / 2;
            Rectangle rect = new Rectangle(20, 20, width, height);

            GraphicsPath pillPath = new GraphicsPath();
            pillPath.AddArc(rect.X, rect.Y, width, radius * 2, 180, 180); // 위쪽 반원
            pillPath.AddLine(rect.X, rect.Y + radius, rect.X, rect.Y + height - radius); // 왼쪽 직선
            pillPath.AddArc(rect.X, rect.Y + height - radius * 2, width, radius * 2, 0, 180); // 아래쪽 반원
            pillPath.AddLine(rect.X + width, rect.Y + height - radius, rect.X + width, rect.Y + radius); // 오른쪽 직선

            g.DrawPath(Pens.Black, pillPath);

            // 클리핑 영역 설정
            Region clipRegion = new Region(pillPath);
            g.SetClip(clipRegion, CombineMode.Replace);

            // 채우기
            using (SolidBrush brush = new SolidBrush(Color.Blue))
            {
                Rectangle fillRect = new Rectangle(rect.X, rect.Y + rect.Height - (int)(rect.Height * fillPercentage), rect.Width, (int)(rect.Height * fillPercentage));
                g.FillRectangle(brush, fillRect);
            }
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (isFilling)
            {
                fillPercentage += 0.01f; // 채워지는 비율 증가
                if (fillPercentage > 1)
                {
                    fillPercentage = 1; // 최대 100%로 제한
                    timer.Stop(); // 타이머 중지
                }
            }
            else
            {
                fillPercentage -= 0.01f; // 비워지는 비율 감소
                if (fillPercentage < 0)
                {
                    fillPercentage = 0; // 최소 0%로 제한
                    timer.Stop(); // 타이머 중지
                }
            }
            this.Invalidate(); // 컨트롤을 다시 그리기
        }

        private void OnRefillButtonClick(object sender, EventArgs e)
        {
            isFilling = true; // 채우기 모드로 설정
            fillPercentage = 0; // 채워지는 비율 초기화
            timer.Start(); // 타이머 다시 시작
        }

        private void OnEmptyButtonClick(object sender, EventArgs e)
        {
            isFilling = false; // 비우기 모드로 설정
            fillPercentage = 0.77f; // 비워지는 비율 초기화
            timer.Start(); // 타이머 다시 시작
        }
    }
}
