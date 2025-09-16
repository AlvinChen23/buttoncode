namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "red right";
            //pictureBox1.BackColor = Color.Red;
            pictureBox1.BackgroundImage = Properties.Resources._9142212748_790701731_310x310;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "green right";
            //pictureBox1.BackColor = Color.Green;
            pictureBox1.BackgroundImage = Properties.Resources.Flag_of_Democratic_Progressive_Party_svg;
        }
    }
}

