using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsProject
{
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }

      

        private void button1_Click(object sender, EventArgs e)
        {
            // Clear previous output
            label6.Text = "";

            // Check if input is valid
            if (int.TryParse(textBox1.Text, out int num))
            {
                string pattern = "";

                // Generate the star pattern
                for (int i = 1; i <= num; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        pattern += "*";
                    }
                    pattern += "\n"; // move to next line
                }

                // Display pattern in label
                label6.Text = pattern;
            }
            else
            {
                MessageBox.Show("Please enter a valid number!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
