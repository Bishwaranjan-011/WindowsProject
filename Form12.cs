namespace WindowsProject
{
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            listBox1.Items.Add("India");
            listBox1.Items.Add("Aus");


            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                txtSelectedItem.Text = listBox1.SelectedItem.ToString();
                txtSelectedIndex.Text = listBox1.SelectedIndex.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string item = txtSelectedItem.Text.Trim();
            if (item != "")
                listBox1.Items.Add(item);
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string item = txtSelectedItem.Text.Trim();
            if (item != "" && int.TryParse(txtSelectedIndex.Text, out int index))
            {
                if (index >= 0 && index <= listBox1.Items.Count)
                    listBox1.Items.Insert(index, item);
                else
                    MessageBox.Show("Invalid index!");
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string item = txtSelectedItem.Text.Trim();
            if (listBox1.Items.Contains(item))
                listBox1.Items.Remove(item);
            else
                MessageBox.Show("Item not found!");
        }

        private void btnRemoveAt_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSelectedIndex.Text, out int index))
            {
                if (index >= 0 && index < listBox1.Items.Count)
                    listBox1.Items.RemoveAt(index);
                else
                    MessageBox.Show("Invalid index!");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
