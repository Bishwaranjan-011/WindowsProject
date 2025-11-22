namespace WindowsProject
{
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void btnRed_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Red;
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Green;
        }

        private void btnYellow_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Goldenrod;
        }
    }
}
