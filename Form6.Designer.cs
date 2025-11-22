namespace WindowsProject
{
    partial class Form6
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
            button1 = new Button();
            button2 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(25, 12);
            button1.Name = "button1";
            button1.Size = new Size(231, 46);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(25, 81);
            button2.Name = "button2";
            button2.Size = new Size(231, 46);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(25, 151);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(231, 35);
            textBox1.TabIndex = 2;
            textBox1.Text = "TextBox1";
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(25, 208);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(231, 35);
            textBox2.TabIndex = 3;
            textBox2.Text = "TextBox2";
            textBox2.TextAlign = HorizontalAlignment.Center;
            textBox2.Click += button1_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(11F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(277, 255);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Form6";
            Text = "Form6";
            Click += button1_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private TextBox textBox2;
    }
}