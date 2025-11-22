using System.Data;
using Microsoft.Data.SqlClient;


namespace WindowsProject
{
    public partial class DBForm13 : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader dr;

        public DBForm13()
        {
            InitializeComponent();
        }

        private void DBForm13_Load(object sender, EventArgs e)
        {
            con = new SqlConnection("Data Source=BISHWARANJANDAS\\SQLEXPRESS;Database=CSDB;" +
                 "Integrated Security = SSPI;Encrypt=True;TrustServerCertificate=True;");

            cmd = new SqlCommand("Select Deptno, Dname, Location From Dept Order By Deptno", con);

            con.Open();

            dr = cmd.ExecuteReader();

            label1.Text = dr.GetName(0) + ": ";
            label2.Text = dr.GetName(1) + ": ";
            label3.Text = dr.GetName(2) + ": ";

            ShowData();

        }
        private void ShowData()
        {
            if (dr.Read())
            {
                textBox1.Text = dr.GetValue(0).ToString();
                textBox2.Text = dr[1].ToString();
                textBox3.Text = dr["Location"].ToString();
            }
            else
            {
                MessageBox.Show("You are at the last record of table.", "Information", MessageBoxButtons.OK,
            MessageBoxIcon.Information);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            ShowData();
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
                                         