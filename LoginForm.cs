using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private int failedAttempts;

        public LoginForm()
        {
            InitializeComponent();
            lnkRegister.LinkClicked += lnkRegister_LinkClicked;
            btnLogin.Click += btnLogin_Click;
            chkShowPassword.CheckedChanged += (sender, e) =>
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            lnkTestConnection.LinkClicked += lnkTestConnection_LinkClicked;
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm form = new RegisterForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                txtUsername.Text = form.RegisteredUsername;
                txtPassword.Clear();
                chkShowPassword.Checked = false;
                lblMessage.Text = "";
                MessageBox.Show(this, form.NeedsApproval
                    ? "Account created. A Super Admin must approve your shop before you can sign in."
                    : "Account created. You can sign in now.",
                    "Registration successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                string error;
                User user = userRepository.Login(txtUsername.Text.Trim(),
                    txtPassword.Text, out error);
                txtPassword.Clear();
                chkShowPassword.Checked = false;

                if (user == null)
                {
                    failedAttempts++;
                    lblMessage.Text = error + " (Attempt " + failedAttempts + " of 3)";
                    txtPassword.Focus();
                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text = "Too many failed attempts. Please restart ShopEase.";
                    }
                    return;
                }

                failedAttempts = 0;
                Session.CurrentUser = user;
                Form dashboard = user.CreateDashboard();
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.Show();
                Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
            Show();
            txtUsername.Focus();
        }

        private void lnkTestConnection_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    MessageBox.Show("Connected to " + con.Database);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Database error");
            }
        }
    }
}