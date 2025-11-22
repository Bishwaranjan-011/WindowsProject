using Microsoft.Data.SqlClient;
using System.Data;

namespace WindowsProject
{
    public partial class CrudForm14 : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader dr;
        public CrudForm14()
        {
            InitializeComponent();
        }

        private void CrudForm14_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source = BISHWARANJANDAS\\SQLEXPRESS;Database = CSDB;Integrated Security=True;TrustServerCertificate=True;");
            cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            LoadData();
        }
        private void LoadData()
        {
            cmd.CommandText = "Select Eno,Ename,Job,Salary,Status From Employee Where status=1 Order by Eno";
            dr = cmd.ExecuteReader();
            showData();
        }
        private void showData()
        {
            if (dr.Read())
            {
                textBox1.Text = dr["Eno"].ToString();
                textBox2.Text = dr["Ename"].ToString();
                textBox3.Text = dr["Job"].ToString();
                textBox4.Text = dr["Salary"].ToString();
                checkBox1.Checked = (bool)dr["Status"];
            }
            else
            {
                MessageBox.Show("You are at the last record of data", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            showData();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox)
                {
                    TextBox tb = ctrl as TextBox;
                    tb.Clear();
                }
            }
            checkBox1.Checked = false;
            dr.Close();
            cmd.CommandText = "Select IsNull(Max(Eno), 1000) + 1 From Employee";
            textBox1.Text = cmd.ExecuteScalar().ToString();
            checkBox1.Enabled = btnInsert.Enabled = true;
            textBox2.Focus();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            cmd.CommandText = $"Insert Into Employee (Eno, Ename, Job, Salary, Status) Values ('{textBox1.Text}','{textBox2.Text}','{textBox3.Text}', {textBox4.Text}, {Convert.ToInt32(checkBox1.Checked)})";
            if (cmd.ExecuteNonQuery() > 0)
            {
                MessageBox.Show("Insert operations is successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                checkBox1.Enabled = btnInsert.Enabled = false;
            }
            else
            {
                MessageBox.Show("Failed inserting record into the table.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            dr.Close();
            cmd.CommandText = $"Update Employee Set Ename='{textBox2.Text}', Job='{textBox3.Text}', Salary ={textBox4.Text} Where Eno = {textBox1.Text}";
            if (cmd.ExecuteNonQuery() > 0)
            {
                MessageBox.Show("Update operations is successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Failed updating record in the table.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure of deleting the current record?", "Confirmation", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dr.Close();
                //To delete a record permenently use the below code:
                //cmd.CommandText = $"Delete From Employee Where Eno={textBox1.Text}";
                //Or
                //To mark the record as deleted use the below code:
                cmd.CommandText = $"Update Employee Set Status=0 Where Eno={textBox1.Text}";
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Delete operations is successful.", "Success", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Failed deleting the record from table.", "Failure", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                }
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (con.State != ConnectionState.Closed)
            {
                con.Close();
            }
            this.Close();
        }
    }
}
