using Microsoft.VisualBasic;

namespace AtYarısı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
        }
        Random rnd = new Random();
        private void timer1_Tick(object sender, EventArgs e)
        {
            int sure = Convert.ToInt32(label8.Text);
            sure++;
            label8.Text = sure.ToString();


            pictureBox1.Left = pictureBox1.Left + rnd.Next(5, 20);
            pictureBox2.Left = pictureBox2.Left + rnd.Next(5, 20);
            pictureBox3.Left = pictureBox3.Left + rnd.Next(5, 20);
            int bitisuzaklıgı = label5.Left;

            if (pictureBox1.Left > pictureBox2.Left + 5 && pictureBox1.Left > pictureBox3.Left + 5)
            { label6.Text = "1. At Yarışı Önde Götürüyor."; }
            if (pictureBox2.Left > pictureBox1.Left + 5 && pictureBox2.Left > pictureBox3.Left + 5)
            { label6.Text = "2. At İyi Bir Atakla Öne Geçti."; }
            if (pictureBox3.Left > pictureBox1.Left + 5 && pictureBox3.Left > pictureBox2.Left + 5)
            { label6.Text = "3. At Liderliği Ele Geçirdi."; }


            if (pictureBox1.Left + pictureBox1.Width >= bitisuzaklıgı)
            {
                timer1.Enabled = false;
                label6.Text = "1. At Kazandı";
            }
            if (pictureBox2.Left + pictureBox2.Width >= bitisuzaklıgı)
            {
                timer1.Enabled = false;
                label6.Text = "2. At Kazandı";
            }
            if (pictureBox3.Left + pictureBox3.Width >= bitisuzaklıgı)
            {
                timer1.Enabled = false;
                label6.Text = "3. At Kazandı";
            }

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            pictureBox1.Left = 0;
            pictureBox2.Left = 0;
            pictureBox3.Left = 0;
            label8.Text = "0";
            label6.Text = "Yarış Başladı";
            timer1.Enabled = true;


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
