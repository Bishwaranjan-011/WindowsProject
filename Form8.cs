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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                MessageBox.Show("RadioButton1 is clicked.");
            }
            else if (radioButton2.Checked)
            {
                MessageBox.Show("RadioButton2 is clicked.");
            }
            else if(radioButton3.Checked)
            {
                MessageBox.Show("RadioButton3 is clicked.");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                MessageBox.Show("CheckBox1 is clicked.");
            }
            if (checkBox2.Checked)
            {
                MessageBox.Show("CheckBox2 is clicked.");
            }
            if (checkBox3.Checked)
            {
                MessageBox.Show("CheckBox3 is clicked.");
            }
        }
    }
}
