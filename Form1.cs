namespace lab12
{
    public partial class Form1 : Form
    {
        private int clickCount = 0;
        private int elapsedTime = 0;

        public Form1()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();

            buttonClick.Image = Properties.Resources.button;
            buttonClick.ImageAlign = ContentAlignment.MiddleLeft;
            buttonClick.TextAlign = ContentAlignment.MiddleCenter;
            buttonClick.Size = new Size(80, 80);

            buttonReset.Click += buttonReset_Click;
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            elapsedTime++;
            labelTime.Text = $"время: {elapsedTime} с";
        }

        private void buttonClick_Click(object sender, EventArgs e)
        {
            clickCount++;
            labelClicks.Text = $"нажатий: {clickCount}";

        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            clickCount = 0;
            elapsedTime = 0;
            labelTime.Text = "время: 0 с";
            labelClicks.Text = "нажатий: 0";
        }
    }
}