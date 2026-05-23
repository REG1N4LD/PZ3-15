using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PZ3
{
    public partial class PZ11 : Form
    {
        private Timer timer;
        private double angle = 0;
        private const double step = 0.05;
        private const double a = 6;      
        private const int radius = 15;   
        private float centerX, centerY;

        
        public PZ11()
        {
            InitializeComponent();
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Paint += PZ11_Paint;
            this.Load += PZ11_Load;
            this.Resize += (s, e) => { centerX = this.ClientSize.Width / 2; centerY = this.ClientSize.Height / 2; };
            timer = new Timer { Interval = 30 };
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            angle += step;
            System.Diagnostics.Debug.WriteLine($"angle = {angle}");
            Invalidate();
        }

        private void PZ11_Load(object sender, EventArgs e)
        {
            centerX = this.ClientSize.Width / 2;
            centerY = this.ClientSize.Height / 2;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            angle += step;
            Invalidate();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            timer.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timer.Stop();
            angle = 0;
            Invalidate();
        }

        private void PZ11_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            double maxAngle = 15; 
            PointF[] spiralPoints = new PointF[(int)(maxAngle / 0.05) + 1];
            for (int i = 0; i <= spiralPoints.Length - 1; i++)
            {
                double ang = i * 0.05;
                double r = a * ang;
                float x = centerX + (float)(r * Math.Cos(ang));
                float y = centerY + (float)(r * Math.Sin(ang));
                spiralPoints[i] = new PointF(x, y);
            }
            g.DrawLines(Pens.Gray, spiralPoints);

            double rCur = a * angle;
            float xCur = centerX + (float)(rCur * Math.Cos(angle));
            float yCur = centerY + (float)(rCur * Math.Sin(angle));
            g.DrawEllipse(Pens.Blue, xCur - radius, yCur - radius, radius * 2, radius * 2);
        }
    }
}
