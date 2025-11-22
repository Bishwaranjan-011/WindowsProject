using Microsoft.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace WindowsProject
{
    public partial class GridDemo : Form
    {
        DataSet ds;
        SqlDataAdapter da;

        public GridDemo()
        {
            InitializeComponent();
        }

        private void GridDemo_Load(object sender, EventArgs e)
        {
            string ConStr = ConfigurationManager.ConnectionStrings["SqlConStr"].ConnectionString;
            da = new SqlDataAdapter("Select Eno, Ename, Job, Salary From Employee Order By Eno", ConStr);
            ds = new DataSet();
            da.Fill(ds, "Employee");
            dataGridView1.DataSource = ds.Tables[0];

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlCommandBuilder sb = new SqlCommandBuilder(da);
            da.Update(ds, "Employee");
            MessageBox.Show("Data saved to Database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
