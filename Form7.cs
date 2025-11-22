namespace WindowsProject
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (sender is Button)
            {
                Button b = (Button)sender;
                if(b.Name == "button1")
                {
                    MessageBox.Show("button 1 is Clicked.");
                }
                else
                {
                    MessageBox.Show("button 2 is Clicked.");
                }
            }
            else if(sender is TextBox)
            {
                TextBox t = (TextBox)sender;
                if(t.Name == "textBox1")
                {
                    MessageBox.Show("TextBox 1 is Clicked.");
                }
                else
                {
                    MessageBox.Show("TextBox 2 is Clicked.");
                }
            }
            else
            {
                MessageBox.Show("Form7 is Clicked.");
            }
        }
    }
}
