using System;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ShopEase.Data;

namespace ShopEase.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        public string RegisteredUsername { get; private set; }
        public bool NeedsApproval { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndexChanged += RoleChanged;
            cmbRole.SelectedIndex = 0;
            btnRegister.Click += btnRegister_Click;
        }

        private void RoleChanged(object sender, EventArgs e)
        {
            grpShop.Enabled = cmbRole.Text == "ShopOwner";
            errorProvider.SetError(txtShopName, "");
            errorProvider.SetError(cmbLocation, "");
            lblHint.Text = grpShop.Enabled
                ? "A Super Admin must approve your shop before you can sign in."
                : "Customers can sign in immediately after registration.";
        }

        private bool Invalid(Control field, string message)
        {
            errorProvider.SetError(field, message);
            lblError.Text = message;
            field.Focus();
            return false;
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
                return Invalid(txtFullName, "Enter your full name.");
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
                return Invalid(txtUsername, "Choose a username.");
            string email = txtEmail.Text.Trim();
            try
            {
                if (new MailAddress(email).Address != email)
                    return Invalid(txtEmail, "Enter a valid email address.");
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
            {
                return Invalid(txtEmail, "Enter a valid email address.");
            }
            string phone = txtPhone.Text.Trim();
            if (phone.Length > 0 && !Regex.IsMatch(phone, @"^\+?[0-9][0-9 ()-]*$"))
                return Invalid(txtPhone, "Check your phone number or leave it blank.");
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
                return Invalid(txtPassword, "Enter a password.");
            if (txtPassword.Text != txtConfirmPassword.Text)
                return Invalid(txtConfirmPassword, "The passwords do not match.");
            if (grpShop.Enabled && string.IsNullOrWhiteSpace(txtShopName.Text))
                return Invalid(txtShopName, "Enter the shop name.");
            if (grpShop.Enabled && string.IsNullOrWhiteSpace(cmbLocation.Text))
                return Invalid(cmbLocation, "Choose or type a shop location.");
            return true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            bool owner = cmbRole.Text == "ShopOwner";
            try
            {
                if (userRepository.UsernameExists(username))
                {
                    Invalid(txtUsername, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(email))
                {
                    Invalid(txtEmail, "This email is already registered.");
                    return;
                }
                userRepository.Register(txtFullName.Text.Trim(), username, txtPassword.Text,
                    email, txtPhone.Text.Trim(), cmbRole.Text,
                    owner ? txtShopName.Text.Trim() : null,
                    owner ? cmbLocation.Text.Trim() : null);
                RegisteredUsername = username;
                NeedsApproval = owner;
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                lblError.Text = ex.Number == 2601 || ex.Number == 2627
                    ? "That username or email is already registered."
                    : "Could not create the account. Check the database connection.";
            }
        }
    }
}