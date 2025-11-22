namespace WindowsProject
{
    partial class Form11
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
            textBox1 = new TextBox();
            btnRed = new Button();
            btnGreen = new Button();
            btnYellow = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.InactiveBorder;
            textBox1.Location = new Point(112, 66);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(194, 28);
            textBox1.TabIndex = 0;
            // 
            // btnRed
            // 
            btnRed.Font = new Font("Algerian", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnRed.ForeColor = Color.Red;
            btnRed.Location = new Point(36, 155);
            btnRed.Name = "btnRed";
            btnRed.Size = new Size(96, 44);
            btnRed.TabIndex = 1;
            btnRed.Text = "RED";
            btnRed.UseVisualStyleBackColor = true;
            // 
            // btnGreen
            // 
            btnGreen.Font = new Font("Algerian", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnGreen.ForeColor = Color.Lime;
            btnGreen.Location = new Point(155, 155);
            btnGreen.Name = "btnGreen";
            btnGreen.Size = new Size(98, 44);
            btnGreen.TabIndex = 2;
            btnGreen.Text = "GREEN";
            btnGreen.UseVisualStyleBackColor = true;
            // 
            // btnYellow
            // 
            btnYellow.Font = new Font("Algerian", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnYellow.ForeColor = Color.Yellow;
            btnYellow.Location = new Point(276, 155);
            btnYellow.Name = "btnYellow";
            btnYellow.Size = new Size(98, 44);
            btnYellow.TabIndex = 3;
            btnYellow.Text = "YELLOW";
            btnYellow.UseVisualStyleBackColor = true;
            // 
            // Form11
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(431, 238);
            Controls.Add(btnYellow);
            Controls.Add(btnGreen);
            Controls.Add(btnRed);
            Controls.Add(textBox1);
            Name = "Form11";
            Text = "Form11";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button btnRed;
        private Button btnGreen;
        private Button btnYellow;
    }
}