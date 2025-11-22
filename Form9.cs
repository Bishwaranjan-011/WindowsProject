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
    public partial class Form9 : Form
    {
        int Count = 0;
        public Form9()
        {
            InitializeComponent();
        }

        private void cbC_CheckedChanged(object sender, EventArgs e)
        {
            rdNormal.Checked = true;
            CheckBox cb = sender as CheckBox;
            int Amt = int.Parse(txtFees.Text);
            if (cb.Checked)
            {
                Count += 1;
                Amt += Convert.ToInt32(cb.Tag);
            }
            else
            {
                Count -= 1;
                Amt -= Convert.ToInt32(cb.Tag);
            }
            txtFees.Text = Amt.ToString();
        }

        private void rdNormal_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            int Amt = int.Parse(txtFees.Text);
            if (rb.Checked)
            {
                Amt += (Convert.ToInt32(rb.Tag) * Count);
            }
            else
            {
                Amt -= (Convert.ToInt32(rb.Tag) * Count);
            }
            txtFees.Text = Amt.ToString();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in gbCourses.Controls)
            {
                CheckBox cb = ctrl as CheckBox;
                cb.Checked = false;
            }
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    TextBox tb = (TextBox)ctrl;
                    tb.Clear();
                }
            }
            txtFees.Text = "0";
            txtName.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
