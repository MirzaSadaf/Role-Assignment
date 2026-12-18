namespace ShopEase.Forms
{
    partial class LoginForm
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

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.LinkLabel lnkRegister;
        private System.Windows.Forms.LinkLabel lnkTestConnection;

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lnkRegister = new System.Windows.Forms.LinkLabel();
            this.lnkTestConnection = new System.Windows.Forms.LinkLabel();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(434, 90);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.BackColor = System.Drawing.Color.MidnightBlue;
            // lblTitle
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(30, 9);
            this.lblTitle.Size = new System.Drawing.Size(370, 41);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "ShopEase";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            // lblSubtitle
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Location = new System.Drawing.Point(32, 51);
            this.lblSubtitle.Size = new System.Drawing.Size(370, 26);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Mini Marketplace - please sign in";
            this.lblSubtitle.ForeColor = System.Drawing.Color.White;
            // lblUsername
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Location = new System.Drawing.Point(30, 106);
            this.lblUsername.Size = new System.Drawing.Size(370, 21);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "Username";
            // txtUsername
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Location = new System.Drawing.Point(32, 129);
            this.txtUsername.Size = new System.Drawing.Size(370, 27);
            this.txtUsername.TabIndex = 4;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.MaxLength = 50;
            // lblPassword
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Location = new System.Drawing.Point(30, 169);
            this.lblPassword.Size = new System.Drawing.Size(370, 21);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";
            // txtPassword
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Location = new System.Drawing.Point(32, 192);
            this.txtPassword.Size = new System.Drawing.Size(370, 27);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.UseSystemPasswordChar = true;
            // chkShowPassword
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Location = new System.Drawing.Point(32, 226);
            this.chkShowPassword.Size = new System.Drawing.Size(250, 24);
            this.chkShowPassword.TabIndex = 7;
            this.chkShowPassword.Text = "Show password";
            // btnLogin
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Location = new System.Drawing.Point(32, 261);
            this.btnLogin.Size = new System.Drawing.Size(370, 41);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Login";
            this.btnLogin.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            // lblMessage
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Location = new System.Drawing.Point(30, 309);
            this.lblMessage.Size = new System.Drawing.Size(374, 46);
            this.lblMessage.TabIndex = 9;
            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            // lnkRegister
            this.lnkRegister.Name = "lnkRegister";
            this.lnkRegister.Location = new System.Drawing.Point(30, 365);
            this.lnkRegister.Size = new System.Drawing.Size(374, 26);
            this.lnkRegister.TabIndex = 10;
            this.lnkRegister.Text = "New here? Create an account";
            this.lnkRegister.LinkColor = System.Drawing.Color.MidnightBlue;
            // lnkTestConnection
            this.lnkTestConnection.Name = "lnkTestConnection";
            this.lnkTestConnection.Location = new System.Drawing.Point(30, 400);
            this.lnkTestConnection.Size = new System.Drawing.Size(374, 26);
            this.lnkTestConnection.TabIndex = 11;
            this.lnkTestConnection.Text = "Test database connection";
            this.lnkTestConnection.LinkColor = System.Drawing.Color.MidnightBlue;
            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(434, 461);
            this.Controls.Add(this.pnlHeader);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lnkRegister);
            this.Controls.Add(this.lnkTestConnection);
            this.AccessibleName = "LoginForm";
            this.AcceptButton = this.btnLogin;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ShopEase - Login";
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

