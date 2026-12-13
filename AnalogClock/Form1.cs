namespace AnalogClock
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Graphics gr;
        Pen penOut, penHour, penMinute, penSecond;
        Rectangle recOut, recHour, recminute, recSecond;

        int second, minute, hour, x = 200, y = 100, w = 300, h = 300;

        private void Form1_Load(object sender, EventArgs e)
        {
            gr = this.CreateGraphics();
            gr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        }

        private void rbtnSystem_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnSystem.Checked) dtClock.Enabled = false;
        }

        private void rbtnManuel_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnManuel.Checked) dtClock.Enabled = true;
        }

        private void btnDisplayClock_Click(object sender, EventArgs e)
        {
            int maxAngle = 360;
            recOut = new Rectangle(new Point(x, y), new Size(w, h));
            penOut = new Pen(Color.Black, 2);
            for (int i = 0; i <= maxAngle; i += 2)
            {
                gr.DrawArc(penOut, recOut, 0, i);
                Thread.Sleep(10);
            }
            if (rbtnSystem.Checked)
            {
                second = DateTime.Now.Second;
                minute = DateTime.Now.Minute;
                hour = DateTime.Now.Hour;
            }
            else
            {
                second = dtClock.Value.Second;
                minute = dtClock.Value.Minute;
                hour = dtClock.Value.Hour;
            }
            tmrDrawClock.Start();
        }

        private void tmrDrawClock_Tick(object sender, EventArgs e)
        {
            gr.Clear(this.BackColor);
            gr.DrawArc(penOut, recOut, 0, 360);
            recSecond = new Rectangle(new Point(x + 5, y + 5), new Size(w - 10, h - 10));
            recminute = new Rectangle(new Point(x + 10, y + 10), new Size(w - 20, h - 20));
            recHour = new Rectangle(new Point(x + 15, y + 15), new Size(w - 30, h - 30));

            penHour = new Pen(Color.Red, 3);
            penMinute = new Pen(Color.Green, 3);
            penSecond = new Pen(Color.Blue, 3);

            int startSecond, startMinute, startHour, angle = 250;
            second++;
            if (second == 60)
            {
                second = 0; minute++;
                if (minute == 60)
                {
                    minute = 0; hour++;
                    if (hour == 12) hour = 0;
                }
            }
            startSecond = second * 6;
            startMinute = minute * 6;
            startHour = (hour % 12) * 30;

            gr.DrawArc(penSecond, recSecond, angle + startSecond, 40);
            gr.DrawArc(penMinute, recminute, angle + 10 + startMinute, 20);
            gr.DrawArc(penHour, recHour, angle + 15 + startHour, 10);

            gr.DrawLine(penOut, 200, 250, 250, 250);
            gr.DrawLine(penOut, 450, 250, 500, 250);
            gr.DrawLine(penOut, 348, 100, 348, 150);
            gr.DrawLine(penOut, 352, 100, 352, 150);
            gr.DrawLine(penOut, 350, 350, 350, 400);

        }
    }
}
