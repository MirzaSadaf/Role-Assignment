using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Models;
using ShopEase.Data;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class SuperAdminForm : Form
    {
        private readonly SuperAdmin admin;
        private readonly UserRepository userRepository = new UserRepository();
        private DataTable users;

        public SuperAdminForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = cmbStatus.SelectedIndex = 0;
            txtSearch.TextChanged += ApplyFilters;
            cmbRole.SelectedIndexChanged += ApplyFilters;
            cmbStatus.SelectedIndexChanged += ApplyFilters;
            btnRefresh.Click += (s,e) => LoadUsers();
            btnLogout.Click += (s,e) => Close();
            btnApprove.Click += (s,e) => ChangeStatus("Active");
            btnSuspend.Click += (s,e) => ChangeStatus("Suspended");
            dgvUsers.SelectionChanged += (s,e) => UpdateActions();
            dgvUsers.CellFormatting += FormatRow;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(229,235,248);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.MidnightBlue;
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50,74,151);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsers.DefaultCellStyle.Padding = new Padding(4,0,0,0);
            dgvUsers.RowTemplate.Height = 34;
        }

        public SuperAdminForm(SuperAdmin admin) : this()
        {
            this.admin = admin;
            lblTitle.Text = "Welcome, " + admin.FullName;
            lblTitle.Width = 558;
            
            var categories = MarketDialogs.ActionButton(btnLogout.Parent,"Categories",687,22,132,()=>MarketDialogs.Categories(this));
            var sales = MarketDialogs.ActionButton(btnLogout.Parent,"Platform sales",829,22,145,()=>MarketDialogs.Sales(this));
            categories.Anchor = sales.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            if (admin == null || Session.CurrentUser != admin) { Close(); return; }
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                users = userRepository.GetUsers();
                lblTotals.Text = "Users   " + users.Rows.Count + "          Pending approval   " +
                    users.Select("Status = 'Pending'").Length + "          Suspended   " +
                    users.Select("Status = 'Suspended'").Length + "          Platform sales   Tk " + Marketplace.Total().ToString("N2");
                ApplyFilters(this, EventArgs.Empty);
            }
            catch (SqlException)
            {
                users = null;
                dgvUsers.DataSource = null;
                lblTotals.Text = "Cannot load users. Check your connection and click Refresh.";
                UpdateActions();
            }
        }

        private void ApplyFilters(object sender, EventArgs e)
        {
            if (users == null) return;
            DataTable result = users.Clone();
            string term = txtSearch.Text.Trim();
            foreach (DataRow row in users.Rows)
            {
                if (cmbRole.SelectedIndex > 0 && row["Role"].ToString() != cmbRole.Text) continue;
                if (cmbStatus.SelectedIndex > 0 && row["Status"].ToString() != cmbStatus.Text) continue;
                string search = string.Join(" ", row["FullName"], row["Username"],
                    row["Email"], row["Phone"], row["ShopName"]);
                if (search.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.ImportRow(row);
            }
            dgvUsers.DataSource = result;
            string[] headers = { "ID", "Full name", "Username", "Email", "Phone", "Role", "Status", "Shop", "Joined" };
            int[] widths = { 48, 134, 103, 186, 115, 108, 102, 112, 115 };
            for (int i = 0; i < headers.Length; i++)
            {
                dgvUsers.Columns[i].HeaderText = headers[i];
                dgvUsers.Columns[i].Width = widths[i];
            }
            dgvUsers.Columns["CreatedAt"].DefaultCellStyle.Format = "dd MMM yyyy";
            dgvUsers.ClearSelection();
            lblCount.Text = result.Rows.Count == 0 ? "No matching users" :
                "Showing " + result.Rows.Count + " of " + users.Rows.Count;
            UpdateActions();
        }

        private void FormatRow(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView row = dgvUsers.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (row == null) return;
            string status = row["Status"].ToString();
            if (status == "Pending") e.CellStyle.BackColor = Color.FromArgb(255,246,197);
            if (status == "Suspended") e.CellStyle.ForeColor = Color.Maroon;
        }

        private DataRowView SelectedUser()
        {
            return dgvUsers.SelectedRows.Count == 1 ?
                dgvUsers.SelectedRows[0].DataBoundItem as DataRowView : null;
        }

        private void UpdateActions()
        {
            DataRowView row = SelectedUser();
            bool allowed = row != null && row["Role"].ToString() != "SuperAdmin";
            btnApprove.Enabled = allowed && row["Status"].ToString() != "Active";
            btnSuspend.Enabled = allowed && row["Status"].ToString() != "Suspended";
        }

        private void ChangeStatus(string newStatus)
        {
            DataRowView row = SelectedUser();
            if (row == null || row["Role"].ToString() == "SuperAdmin") return;
            string question = "Set " + row["FullName"] + " (@" + row["Username"] +
                ") to " + newStatus + "?";
            if (MessageBox.Show(this, question, "Confirm account change",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                != DialogResult.Yes) return;
            try
            {
                if (!userRepository.ChangeStatus((int)row["UserId"], newStatus, row["Status"].ToString()))
                    MessageBox.Show(this, "No change was made. Please check the refreshed list.");
                LoadUsers();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Could not update the account. Refresh and try again.");
            }
        }
    }
}

