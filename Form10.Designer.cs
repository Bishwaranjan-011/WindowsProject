namespace WindowsProject
{
    partial class Form10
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
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtName = new TextBox();
            txtpwd = new TextBox();
            txtCPwd = new TextBox();
            maskedTextBox1 = new MaskedTextBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnSave = new Button();
            btnClose = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Cyan;
            label1.Font = new Font("Algerian", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(301, 23);
            label1.TabIndex = 0;
            label1.Text = "Registration Form";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.Cyan;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ImageAlign = ContentAlignment.TopLeft;
            label2.Location = new Point(12, 42);
            label2.Name = "label2";
            label2.Size = new Size(120, 23);
            label2.TabIndex = 1;
            label2.Text = "User Name:\r\n";
            // 
            // label3
            // 
            label3.BackColor = Color.Cyan;
            label3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ImageAlign = ContentAlignment.TopLeft;
            label3.Location = new Point(12, 71);
            label3.Name = "label3";
            label3.Size = new Size(109, 23);
            label3.TabIndex = 2;
            label3.Text = "PassWord:\r\n";
            // 
            // label4
            // 
            label4.BackColor = Color.Cyan;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ImageAlign = ContentAlignment.TopLeft;
            label4.Location = new Point(11, 103);
            label4.Name = "label4";
            label4.Size = new Size(118, 23);
            label4.TabIndex = 3;
            label4.Text = "Confirm Pwd:";
            // 
            // label5
            // 
            label5.BackColor = Color.Cyan;
            label5.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ImageAlign = ContentAlignment.TopLeft;
            label5.Location = new Point(11, 135);
            label5.Name = "label5";
            label5.Size = new Size(118, 23);
            label5.TabIndex = 4;
            label5.Text = "Date Of Birth:";
            // 
            // label6
            // 
            label6.BackColor = Color.Cyan;
            label6.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ImageAlign = ContentAlignment.TopLeft;
            label6.Location = new Point(12, 168);
            label6.Name = "label6";
            label6.Size = new Size(109, 23);
            label6.TabIndex = 5;
            label6.Text = "Mobile No:";
            // 
            // label7
            // 
            label7.BackColor = Color.Cyan;
            label7.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ImageAlign = ContentAlignment.TopLeft;
            label7.Location = new Point(11, 200);
            label7.Name = "label7";
            label7.Size = new Size(81, 23);
            label7.TabIndex = 6;
            label7.Text = "Email ID:";
            // 
            // label8
            // 
            label8.BackColor = Color.Cyan;
            label8.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ImageAlign = ContentAlignment.TopLeft;
            label8.Location = new Point(11, 233);
            label8.Name = "label8";
            label8.Size = new Size(88, 23);
            label8.TabIndex = 7;
            label8.Text = "Address:";
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.InactiveBorder;
            txtName.ForeColor = SystemColors.MenuText;
            txtName.Location = new Point(138, 43);
            txtName.Name = "txtName";
            txtName.ShortcutsEnabled = false;
            txtName.Size = new Size(171, 23);
            txtName.TabIndex = 8;
            txtName.UseWaitCursor = true;
            // 
            // txtpwd
            // 
            txtpwd.BackColor = SystemColors.InactiveBorder;
            txtpwd.ForeColor = SystemColors.MenuText;
            txtpwd.Location = new Point(138, 72);
            txtpwd.Name = "txtpwd";
            txtpwd.PasswordChar = '*';
            txtpwd.Size = new Size(171, 23);
            txtpwd.TabIndex = 9;
            // 
            // txtCPwd
            // 
            txtCPwd.BackColor = SystemColors.InactiveBorder;
            txtCPwd.ForeColor = SystemColors.MenuText;
            txtCPwd.Location = new Point(138, 104);
            txtCPwd.Name = "txtCPwd";
            txtCPwd.PasswordChar = '*';
            txtCPwd.Size = new Size(171, 23);
            txtCPwd.TabIndex = 10;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.BackColor = SystemColors.InactiveBorder;
            maskedTextBox1.ForeColor = SystemColors.ActiveCaptionText;
            maskedTextBox1.Location = new Point(138, 136);
            maskedTextBox1.Mask = "00/00/0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(171, 23);
            maskedTextBox1.TabIndex = 12;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveBorder;
            textBox1.ForeColor = SystemColors.MenuText;
            textBox1.Location = new Point(138, 169);
            textBox1.Name = "textBox1";
            textBox1.ShortcutsEnabled = false;
            textBox1.Size = new Size(171, 23);
            textBox1.TabIndex = 13;
            textBox1.UseWaitCursor = true;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.InactiveBorder;
            textBox2.ForeColor = SystemColors.MenuText;
            textBox2.Location = new Point(138, 201);
            textBox2.Name = "textBox2";
            textBox2.ShortcutsEnabled = false;
            textBox2.Size = new Size(171, 23);
            textBox2.TabIndex = 14;
            textBox2.UseWaitCursor = true;
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.InactiveBorder;
            textBox3.ForeColor = SystemColors.MenuText;
            textBox3.Location = new Point(138, 233);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ScrollBars = ScrollBars.Both;
            textBox3.ShortcutsEnabled = false;
            textBox3.Size = new Size(171, 49);
            textBox3.TabIndex = 15;
            textBox3.UseWaitCursor = true;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.IndianRed;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.HighlightText;
            btnSave.Location = new Point(11, 303);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(88, 35);
            btnSave.TabIndex = 16;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.IndianRed;
            btnClose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.HighlightText;
            btnClose.Location = new Point(225, 303);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(88, 35);
            btnClose.TabIndex = 17;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.IndianRed;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.HighlightText;
            btnClear.Location = new Point(121, 303);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(88, 35);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // Form10
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(321, 350);
            Controls.Add(btnClear);
            Controls.Add(btnClose);
            Controls.Add(btnSave);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(maskedTextBox1);
            Controls.Add(txtCPwd);
            Controls.Add(txtpwd);
            Controls.Add(txtName);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form10";
            Text = "Form10";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtName;
        private TextBox txtpwd;
        private TextBox txtCPwd;
        private MaskedTextBox maskedTextBox1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button btnSave;
        private Button btnClose;
        private Button btnClear;
    }
}