namespace WindowsProject
{
    partial class Form12
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSelectedItem = new TextBox();
            txtSelectedIndex = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            btnClear = new Button();
            btnInsert = new Button();
            btnRemoveAt = new Button();
            btnClose = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(169, 26);
            label1.Name = "label1";
            label1.Size = new Size(317, 38);
            label1.TabIndex = 0;
            label1.Text = "ListBox in Windows Form";
            label1.UseCompatibleTextRendering = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 128, 0);
            label2.Location = new Point(62, 88);
            label2.Name = "label2";
            label2.Size = new Size(196, 38);
            label2.TabIndex = 1;
            label2.Text = "Selected Items\r\n";
            label2.UseCompatibleTextRendering = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(255, 128, 0);
            label3.Location = new Point(62, 143);
            label3.Name = "label3";
            label3.Size = new Size(183, 38);
            label3.TabIndex = 2;
            label3.Text = "Selected Index";
            label3.UseCompatibleTextRendering = true;
            // 
            // txtSelectedItem
            // 
            txtSelectedItem.BackColor = SystemColors.InactiveCaption;
            txtSelectedItem.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSelectedItem.ForeColor = Color.DarkSlateGray;
            txtSelectedItem.Location = new Point(354, 88);
            txtSelectedItem.Multiline = true;
            txtSelectedItem.Name = "txtSelectedItem";
            txtSelectedItem.Size = new Size(202, 38);
            txtSelectedItem.TabIndex = 3;
            // 
            // txtSelectedIndex
            // 
            txtSelectedIndex.BackColor = SystemColors.InactiveCaption;
            txtSelectedIndex.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSelectedIndex.ForeColor = Color.DarkSlateGray;
            txtSelectedIndex.Location = new Point(354, 143);
            txtSelectedIndex.Multiline = true;
            txtSelectedIndex.Name = "txtSelectedIndex";
            txtSelectedIndex.Size = new Size(202, 38);
            txtSelectedIndex.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MediumSpringGreen;
            btnAdd.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(299, 208);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(138, 53);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.MediumSpringGreen;
            btnRemove.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(299, 291);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(138, 53);
            btnRemove.TabIndex = 7;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.MediumSpringGreen;
            btnClear.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(299, 368);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(138, 53);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.MediumSpringGreen;
            btnInsert.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(484, 208);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(138, 53);
            btnInsert.TabIndex = 9;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnRemoveAt
            // 
            btnRemoveAt.BackColor = Color.MediumSpringGreen;
            btnRemoveAt.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRemoveAt.ForeColor = Color.White;
            btnRemoveAt.Location = new Point(484, 291);
            btnRemoveAt.Name = "btnRemoveAt";
            btnRemoveAt.Size = new Size(138, 53);
            btnRemoveAt.TabIndex = 10;
            btnRemoveAt.Text = "RemoveAt";
            btnRemoveAt.UseVisualStyleBackColor = false;
            btnRemoveAt.Click += btnRemoveAt_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.MediumSpringGreen;
            btnClose.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(484, 368);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 53);
            btnClose.TabIndex = 11;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // listBox1
            // 
            listBox1.BackColor = SystemColors.InactiveCaption;
            listBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listBox1.Location = new Point(62, 218);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(183, 179);
            listBox1.TabIndex = 12;
            // 
            // Form12
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(675, 450);
            Controls.Add(listBox1);
            Controls.Add(btnClose);
            Controls.Add(btnRemoveAt);
            Controls.Add(btnInsert);
            Controls.Add(btnClear);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(txtSelectedIndex);
            Controls.Add(txtSelectedItem);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form12";
            Text = "Form12";
            Load += Form12_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtSelectedItem;
        private TextBox txtSelectedIndex;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnClear;
        private Button btnInsert;
        private Button btnRemoveAt;
        private Button btnClose;
        private ListBox listBox1;
    }
}