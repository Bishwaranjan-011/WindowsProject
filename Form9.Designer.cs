namespace WindowsProject
{
    partial class Form9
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
            txtName = new TextBox();
            txtFees = new TextBox();
            gbCourses = new GroupBox();
            cbHiber = new CheckBox();
            cbMySql = new CheckBox();
            cbPHP = new CheckBox();
            cbHad = new CheckBox();
            cbPy = new CheckBox();
            cbSpring = new CheckBox();
            cbOracle = new CheckBox();
            cbJ2 = new CheckBox();
            cbAJava = new CheckBox();
            cbCJava = new CheckBox();
            cbDev = new CheckBox();
            cbSql = new CheckBox();
            cbMVC = new CheckBox();
            cbNet = new CheckBox();
            cbCS = new CheckBox();
            cbAWS = new CheckBox();
            cbLinux = new CheckBox();
            cbUnix = new CheckBox();
            cbCPP = new CheckBox();
            cbC = new CheckBox();
            gbTrack = new GroupBox();
            rdSuper = new RadioButton();
            rdFast = new RadioButton();
            rdNormal = new RadioButton();
            btnReset = new Button();
            btnClose = new Button();
            gbCourses.SuspendLayout();
            gbTrack.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Lime;
            label1.Font = new Font("Arial Narrow", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(269, 9);
            label1.Name = "label1";
            label1.Size = new Size(233, 32);
            label1.TabIndex = 0;
            label1.Text = "Naresh I Technologies\r\n";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(14, 59);
            label2.Name = "label2";
            label2.Size = new Size(63, 23);
            label2.TabIndex = 1;
            label2.Text = "Name:";
            // 
            // label3
            // 
            label3.ForeColor = SystemColors.Desktop;
            label3.Location = new Point(528, 59);
            label3.Name = "label3";
            label3.Size = new Size(112, 23);
            label3.TabIndex = 2;
            label3.Text = "Total Fees:";
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.ButtonFace;
            txtName.HideSelection = false;
            txtName.Location = new Point(72, 59);
            txtName.Name = "txtName";
            txtName.Size = new Size(206, 27);
            txtName.TabIndex = 3;
            txtName.Text = "\r\n";
            // 
            // txtFees
            // 
            txtFees.BackColor = SystemColors.InactiveBorder;
            txtFees.Location = new Point(614, 59);
            txtFees.Multiline = true;
            txtFees.Name = "txtFees";
            txtFees.ReadOnly = true;
            txtFees.Size = new Size(124, 23);
            txtFees.TabIndex = 4;
            txtFees.Text = "0";
            txtFees.TextAlign = HorizontalAlignment.Right;
            // 
            // gbCourses
            // 
            gbCourses.Controls.Add(cbHiber);
            gbCourses.Controls.Add(cbMySql);
            gbCourses.Controls.Add(cbPHP);
            gbCourses.Controls.Add(cbHad);
            gbCourses.Controls.Add(cbPy);
            gbCourses.Controls.Add(cbSpring);
            gbCourses.Controls.Add(cbOracle);
            gbCourses.Controls.Add(cbJ2);
            gbCourses.Controls.Add(cbAJava);
            gbCourses.Controls.Add(cbCJava);
            gbCourses.Controls.Add(cbDev);
            gbCourses.Controls.Add(cbSql);
            gbCourses.Controls.Add(cbMVC);
            gbCourses.Controls.Add(cbNet);
            gbCourses.Controls.Add(cbCS);
            gbCourses.Controls.Add(cbAWS);
            gbCourses.Controls.Add(cbLinux);
            gbCourses.Controls.Add(cbUnix);
            gbCourses.Controls.Add(cbCPP);
            gbCourses.Controls.Add(cbC);
            gbCourses.ForeColor = SystemColors.ActiveCaptionText;
            gbCourses.Location = new Point(14, 88);
            gbCourses.Name = "gbCourses";
            gbCourses.Size = new Size(726, 189);
            gbCourses.TabIndex = 5;
            gbCourses.TabStop = false;
            gbCourses.Text = "Course Offered";
            // 
            // cbHiber
            // 
            cbHiber.AutoSize = true;
            cbHiber.Location = new Point(569, 155);
            cbHiber.Name = "cbHiber";
            cbHiber.Size = new Size(147, 24);
            cbHiber.TabIndex = 19;
            cbHiber.Tag = "1000";
            cbHiber.Text = "Hibernate(1000)";
            cbHiber.UseVisualStyleBackColor = true;
            cbHiber.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbMySql
            // 
            cbMySql.AutoSize = true;
            cbMySql.Location = new Point(569, 125);
            cbMySql.Name = "cbMySql";
            cbMySql.Size = new Size(110, 24);
            cbMySql.TabIndex = 18;
            cbMySql.Tag = "750";
            cbMySql.Text = "MySql(750)";
            cbMySql.UseVisualStyleBackColor = true;
            cbMySql.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbPHP
            // 
            cbPHP.AutoSize = true;
            cbPHP.Location = new Point(569, 95);
            cbPHP.Name = "cbPHP";
            cbPHP.Size = new Size(105, 24);
            cbPHP.TabIndex = 17;
            cbPHP.Tag = "2000";
            cbPHP.Text = "PHP(2000)";
            cbPHP.UseVisualStyleBackColor = true;
            cbPHP.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbHad
            // 
            cbHad.AccessibleDescription = "";
            cbHad.AutoSize = true;
            cbHad.Location = new Point(569, 65);
            cbHad.Name = "cbHad";
            cbHad.Size = new Size(132, 24);
            cbHad.TabIndex = 16;
            cbHad.Tag = "5000";
            cbHad.Text = "Hadoop(5000)";
            cbHad.UseVisualStyleBackColor = true;
            cbHad.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbPy
            // 
            cbPy.AutoSize = true;
            cbPy.Location = new Point(569, 35);
            cbPy.Name = "cbPy";
            cbPy.Size = new Size(126, 24);
            cbPy.TabIndex = 15;
            cbPy.Tag = "3000";
            cbPy.Text = "Python(3000)";
            cbPy.UseVisualStyleBackColor = true;
            cbPy.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbSpring
            // 
            cbSpring.AutoSize = true;
            cbSpring.Location = new Point(395, 155);
            cbSpring.Name = "cbSpring";
            cbSpring.Size = new Size(122, 24);
            cbSpring.TabIndex = 14;
            cbSpring.Tag = "1500";
            cbSpring.Text = "Spring(1500)";
            cbSpring.UseVisualStyleBackColor = true;
            cbSpring.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbOracle
            // 
            cbOracle.AutoSize = true;
            cbOracle.Location = new Point(395, 125);
            cbOracle.Name = "cbOracle";
            cbOracle.Size = new Size(122, 24);
            cbOracle.TabIndex = 13;
            cbOracle.Tag = "1000";
            cbOracle.Text = "Oracle(1000)";
            cbOracle.UseVisualStyleBackColor = true;
            cbOracle.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbJ2
            // 
            cbJ2.AutoSize = true;
            cbJ2.Location = new Point(395, 95);
            cbJ2.Name = "cbJ2";
            cbJ2.Size = new Size(108, 24);
            cbJ2.TabIndex = 12;
            cbJ2.Tag = "4000";
            cbJ2.Text = "J2EE(4000)";
            cbJ2.UseVisualStyleBackColor = true;
            cbJ2.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbAJava
            // 
            cbAJava.AutoSize = true;
            cbAJava.Location = new Point(395, 65);
            cbAJava.Name = "cbAJava";
            cbAJava.Size = new Size(141, 24);
            cbAJava.TabIndex = 11;
            cbAJava.Tag = "2000";
            cbAJava.Text = "Adv.Java(2000)";
            cbAJava.UseVisualStyleBackColor = true;
            cbAJava.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbCJava
            // 
            cbCJava.AutoSize = true;
            cbCJava.Location = new Point(395, 35);
            cbCJava.Name = "cbCJava";
            cbCJava.Size = new Size(142, 24);
            cbCJava.TabIndex = 10;
            cbCJava.Tag = "1500";
            cbCJava.Text = "CoreJava(1500)";
            cbCJava.UseVisualStyleBackColor = true;
            cbCJava.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbDev
            // 
            cbDev.AutoSize = true;
            cbDev.Location = new Point(195, 155);
            cbDev.Name = "cbDev";
            cbDev.Size = new Size(130, 24);
            cbDev.TabIndex = 9;
            cbDev.Tag = "4000";
            cbDev.Text = "DevOps(4000)";
            cbDev.UseVisualStyleBackColor = true;
            cbDev.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbSql
            // 
            cbSql.AutoSize = true;
            cbSql.Location = new Point(195, 125);
            cbSql.Name = "cbSql";
            cbSql.Size = new Size(137, 24);
            cbSql.TabIndex = 8;
            cbSql.Tag = "500";
            cbSql.Text = "Sql Server(500)";
            cbSql.UseVisualStyleBackColor = true;
            cbSql.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbMVC
            // 
            cbMVC.AutoSize = true;
            cbMVC.Location = new Point(195, 95);
            cbMVC.Name = "cbMVC";
            cbMVC.Size = new Size(109, 24);
            cbMVC.TabIndex = 7;
            cbMVC.Tag = "1000";
            cbMVC.Text = "MVC(1000)";
            cbMVC.UseVisualStyleBackColor = true;
            cbMVC.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbNet
            // 
            cbNet.AutoSize = true;
            cbNet.Location = new Point(195, 65);
            cbNet.Name = "cbNet";
            cbNet.Size = new Size(137, 24);
            cbNet.TabIndex = 6;
            cbNet.Tag = "2000";
            cbNet.Text = "ASP.NET(2000)";
            cbNet.UseVisualStyleBackColor = true;
            cbNet.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbCS
            // 
            cbCS.AutoSize = true;
            cbCS.Location = new Point(195, 35);
            cbCS.Name = "cbCS";
            cbCS.Size = new Size(127, 24);
            cbCS.TabIndex = 5;
            cbCS.Tag = "1500";
            cbCS.Text = "CSharp(1500)";
            cbCS.UseVisualStyleBackColor = true;
            cbCS.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbAWS
            // 
            cbAWS.AutoSize = true;
            cbAWS.Location = new Point(7, 155);
            cbAWS.Name = "cbAWS";
            cbAWS.Size = new Size(110, 24);
            cbAWS.TabIndex = 4;
            cbAWS.Tag = "5000";
            cbAWS.Text = "AWS(5000)";
            cbAWS.UseVisualStyleBackColor = true;
            cbAWS.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbLinux
            // 
            cbLinux.AutoSize = true;
            cbLinux.Location = new Point(7, 125);
            cbLinux.Name = "cbLinux";
            cbLinux.Size = new Size(115, 24);
            cbLinux.TabIndex = 3;
            cbLinux.Tag = "4000";
            cbLinux.Text = "Linux(4000)";
            cbLinux.UseVisualStyleBackColor = true;
            cbLinux.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbUnix
            // 
            cbUnix.AutoSize = true;
            cbUnix.Location = new Point(7, 95);
            cbUnix.Name = "cbUnix";
            cbUnix.Size = new Size(109, 24);
            cbUnix.TabIndex = 2;
            cbUnix.Tag = "1500";
            cbUnix.Text = "Unix(1500)";
            cbUnix.UseVisualStyleBackColor = true;
            cbUnix.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbCPP
            // 
            cbCPP.AutoSize = true;
            cbCPP.Location = new Point(7, 65);
            cbCPP.Name = "cbCPP";
            cbCPP.Size = new Size(104, 24);
            cbCPP.TabIndex = 1;
            cbCPP.Tag = "1000";
            cbCPP.Text = "CPP(1000)";
            cbCPP.UseVisualStyleBackColor = true;
            cbCPP.CheckedChanged += cbC_CheckedChanged;
            // 
            // cbC
            // 
            cbC.AutoSize = true;
            cbC.Location = new Point(7, 35);
            cbC.Name = "cbC";
            cbC.Size = new Size(77, 24);
            cbC.TabIndex = 0;
            cbC.Tag = "750";
            cbC.Text = "C(750)";
            cbC.UseVisualStyleBackColor = true;
            cbC.CheckedChanged += cbC_CheckedChanged;
            // 
            // gbTrack
            // 
            gbTrack.Controls.Add(rdSuper);
            gbTrack.Controls.Add(rdFast);
            gbTrack.Controls.Add(rdNormal);
            gbTrack.Location = new Point(12, 283);
            gbTrack.Name = "gbTrack";
            gbTrack.Size = new Size(726, 82);
            gbTrack.TabIndex = 6;
            gbTrack.TabStop = false;
            gbTrack.Text = "Track";
            // 
            // rdSuper
            // 
            rdSuper.AutoSize = true;
            rdSuper.ForeColor = SystemColors.Desktop;
            rdSuper.Location = new Point(530, 35);
            rdSuper.Name = "rdSuper";
            rdSuper.Size = new Size(136, 24);
            rdSuper.TabIndex = 2;
            rdSuper.TabStop = true;
            rdSuper.Tag = "200";
            rdSuper.Text = "SuperFast(200)";
            rdSuper.UseVisualStyleBackColor = true;
            rdSuper.CheckedChanged += rdNormal_CheckedChanged;
            // 
            // rdFast
            // 
            rdFast.AutoSize = true;
            rdFast.ForeColor = SystemColors.Desktop;
            rdFast.Location = new Point(278, 35);
            rdFast.Name = "rdFast";
            rdFast.Size = new Size(96, 24);
            rdFast.TabIndex = 1;
            rdFast.TabStop = true;
            rdFast.Tag = "100";
            rdFast.Text = "Fast(100)";
            rdFast.UseVisualStyleBackColor = true;
            rdFast.CheckedChanged += rdNormal_CheckedChanged;
            // 
            // rdNormal
            // 
            rdNormal.AutoSize = true;
            rdNormal.ForeColor = SystemColors.Desktop;
            rdNormal.Location = new Point(9, 35);
            rdNormal.Name = "rdNormal";
            rdNormal.Size = new Size(82, 24);
            rdNormal.TabIndex = 0;
            rdNormal.TabStop = true;
            rdNormal.Tag = "0";
            rdNormal.Text = "Normal";
            rdNormal.UseVisualStyleBackColor = true;
            rdNormal.CheckedChanged += rdNormal_CheckedChanged;
            // 
            // btnReset
            // 
            btnReset.ForeColor = SystemColors.Desktop;
            btnReset.Location = new Point(176, 371);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(170, 35);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset Form";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnClose
            // 
            btnClose.ForeColor = SystemColors.Desktop;
            btnClose.Location = new Point(409, 371);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(170, 35);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close Form";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // Form9
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(753, 418);
            Controls.Add(btnClose);
            Controls.Add(btnReset);
            Controls.Add(gbTrack);
            Controls.Add(gbCourses);
            Controls.Add(txtFees);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.Highlight;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form9";
            Text = "Form9";
            TransparencyKey = Color.Transparent;
            gbCourses.ResumeLayout(false);
            gbCourses.PerformLayout();
            gbTrack.ResumeLayout(false);
            gbTrack.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtFees;
        private GroupBox gbCourses;
        private CheckBox cbLinux;
        private CheckBox cbUnix;
        private CheckBox cbCPP;
        private CheckBox cbC;
        private CheckBox cbHiber;
        private CheckBox cbMySql;
        private CheckBox cbPHP;
        private CheckBox cbHad;
        private CheckBox cbPy;
        private CheckBox cbSpring;
        private CheckBox cbOracle;
        private CheckBox cbJ2;
        private CheckBox cbAJava;
        private CheckBox cbCJava;
        private CheckBox cbDev;
        private CheckBox cbSql;
        private CheckBox cbMVC;
        private CheckBox cbNet;
        private CheckBox cbCS;
        private CheckBox cbAWS;
        private GroupBox gbTrack;
        private RadioButton rdSuper;
        private RadioButton rdFast;
        private RadioButton rdNormal;
        private Button btnReset;
        private Button btnClose;
        private TextBox txtName;
    }
}