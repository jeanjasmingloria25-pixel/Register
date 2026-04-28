
using System.Runtime.CompilerServices;

namespace Login_and_Register_System
{
    partial class frmRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            chkShowPassword = new CheckBox();
            btnRegister = new Button();
            btnClear = new Button();
            lblBackToLogin = new Label();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            linkAlreadyHaveAnAccoun = new LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("MS UI Gothic", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(116, 86, 174);
            label1.Location = new Point(45, 80);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(320, 47);
            label1.TabIndex = 0;
            label1.Text = "Welcome Back";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(158, 169);
            label2.Name = "label2";
            label2.Size = new Size(89, 23);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(158, 240);
            label3.Name = "label3";
            label3.Size = new Size(84, 23);
            label3.TabIndex = 3;
            label3.Text = "Password";
            label3.Click += label3_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.FlatStyle = FlatStyle.Flat;
            chkShowPassword.ForeColor = Color.Black;
            chkShowPassword.Location = new Point(165, 330);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(151, 27);
            chkShowPassword.TabIndex = 7;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(116, 86, 174);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(100, 381);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(216, 35);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.FromArgb(116, 86, 174);
            btnClear.Location = new Point(100, 438);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(216, 35);
            btnClear.TabIndex = 9;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click_1;
            // 
            // lblBackToLogin
            // 
            lblBackToLogin.AutoSize = true;
            lblBackToLogin.BackColor = Color.WhiteSmoke;
            lblBackToLogin.Cursor = Cursors.Hand;
            lblBackToLogin.ForeColor = Color.FromArgb(116, 86, 174);
            lblBackToLogin.Location = new Point(134, 523);
            lblBackToLogin.Name = "lblBackToLogin";
            lblBackToLogin.Size = new Size(126, 23);
            lblBackToLogin.TabIndex = 11;
            lblBackToLogin.Text = "Back to LOGIN";
            lblBackToLogin.Click += lblBackToLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(230, 231, 233);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("MS UI Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(98, 282);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(216, 28);
            txtPassword.TabIndex = 12;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(230, 231, 233);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("MS UI Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(98, 209);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(216, 28);
            txtUsername.TabIndex = 13;
            // 
            // linkAlreadyHaveAnAccoun
            // 
            linkAlreadyHaveAnAccoun.AutoSize = true;
            linkAlreadyHaveAnAccoun.ForeColor = Color.FromArgb(116, 86, 174);
            linkAlreadyHaveAnAccoun.LinkColor = Color.Black;
            linkAlreadyHaveAnAccoun.Location = new Point(102, 488);
            linkAlreadyHaveAnAccoun.Name = "linkAlreadyHaveAnAccoun";
            linkAlreadyHaveAnAccoun.Size = new Size(214, 23);
            linkAlreadyHaveAnAccoun.TabIndex = 14;
            linkAlreadyHaveAnAccoun.TabStop = true;
            linkAlreadyHaveAnAccoun.Text = "Already Have An Account";
            linkAlreadyHaveAnAccoun.LinkClicked += linkLabel1_LinkClicked;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(410, 604);
            Controls.Add(linkAlreadyHaveAnAccoun);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(lblBackToLogin);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(chkShowPassword);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(164, 165, 169);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += frmRegister_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void lblBackToLogin_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }

       

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
         
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnRegister;
        private Button btnClear;
        private Label lblBackToLogin;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private LinkLabel linkAlreadyHaveAnAccoun;
        protected CheckBox chkShowPassword;
    }
}

