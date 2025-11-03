using System.Timers;
using System.Windows.Forms; // Add this at the top if not present

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int x = 1000;
        System.Timers.Timer timer = new System.Timers.Timer();
        public Form1()
        {
            timer.Interval = 50;
            timer.AutoReset = true;

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            while (pictureBox4.Location.Y > 32)
            {

                pictureBox4.Top -= 20;
            }
        }
            

        private void pictureBox3_Click(object sender, EventArgs e)
        {
           if (pictureBox4.Location.X != 12)
                pictureBox4.Left -= 332;

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            while (pictureBox4.Location.X != 344)
                pictureBox4.Left += 332;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
                pictureBox4.Top += 15;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                pictureBox4.Top += 2;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
