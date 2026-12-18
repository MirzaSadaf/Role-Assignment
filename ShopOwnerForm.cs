using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Models;
using ShopEase.Utils;
using ShopEase.Data;

namespace ShopEase.Forms
{
    public partial class ShopOwnerForm : Form
    {
        private readonly ShopOwner owner;
        private readonly ProductRepository products = new ProductRepository();
        private readonly ToolStripStatusLabel lblStatus = new ToolStripStatusLabel();
        private readonly ToolStripStatusLabel lblLowStock = new ToolStripStatusLabel();
        private DataTable inventory;
        private int selectedId;

        public ShopOwnerForm()
        {
            InitializeComponent();
            statusStrip.Items.Add(lblStatus);
            statusStrip.Items.Add(lblLowStock);
            lblLowStock.ForeColor = Color.Maroon;
            var file = new ToolStripMenuItem("File");
            file.DropDownItems.Add("Log out", null, Logout);
            var reports = new ToolStripMenuItem("Reports");
            reports.DropDownItems.Add("Sales report", null, Sales);
            reports.DropDownItems.Add("Show low-stock products", null, (s,e) =>
                { txtSearch.Clear(); chkLow.Checked = true; Reload(); });
            menuStrip.Items.Add(file);
            menuStrip.Items.Add(reports);
            btnLogout.Click += Logout;
            btnSales.Click += Sales;
            btnRefresh.Click += (s,e) => Reload();
            btnClear.Click += (s,e) => ClearFields();
            btnAdd.Click += (s,e) => SaveProduct(0);
            btnUpdate.Click += (s,e) => SaveProduct(selectedId);
            btnDelete.Click += DeleteProduct;
            txtSearch.TextChanged += (s,e) => Filter();
            chkLow.CheckedChanged += (s,e) => Filter();
            dgvProducts.CellClick += (s,e) => SelectProduct(e.RowIndex);
            dgvProducts.CellFormatting += FormatRow;
            dgvProducts.RowTemplate.Height = 34;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(229,235,248);
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52,75,150);
        }

        public ShopOwnerForm(ShopOwner owner) : this()
        {
            this.owner = owner;
            lblWelcome.Text = owner.ShopName;
            lblOwner.Text = "Shop Owner   |   " + owner.FullName;
            Text = "Shop Owner Dashboard - " + owner.ShopName;
        }

        private void ShopOwnerForm_Load(object sender, EventArgs e)
        {
            if (owner == null || Session.CurrentUser != owner) { Close(); return; }
            Reload();
        }

        private void Reload()
        {
            try
            {
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
                cmbCategory.DataSource = products.Categories();
                inventory = products.Products();
                grpDetails.Enabled = true;
                Filter();
            }
            catch (SqlException)
            {
                grpDetails.Enabled = false;
                inventory = null;
                dgvProducts.DataSource = null;
                lblStatus.Text = "Cannot load inventory. Check the database and click Refresh.";
                lblLowStock.Text = "";
            }
        }

        private void Filter()
        {
            if (inventory == null) return;
            var result = inventory.Clone();
            foreach (DataRow r in inventory.Rows)
            {
                if (chkLow.Checked && (int)r["Stock"] >= (int)r["MinStock"]) continue;
                string text = string.Join(" ", r["ProductName"], r["Brand"], r["CategoryName"]);
                if (text.IndexOf(txtSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                    result.ImportRow(r);
            }
            dgvProducts.DataSource = result;
            dgvProducts.Columns["CategoryId"].Visible = false;
            string[] names = {"ID","Product","Brand","Category","Price (Tk)","Stock","Min. stock"};
            int[] widths = {45,185,111,115,107,72,98};
            for(int i=0;i<names.Length;i++)
            {
                dgvProducts.Columns[i].HeaderText = names[i];
                dgvProducts.Columns[i].Width = widths[i];
            }
            dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
            lblStatus.Text = "  Showing " + result.Rows.Count + " of " + inventory.Rows.Count + " products";
            lblLowStock.Text = "     Below minimum in shop: " + inventory.Select("Stock < MinStock").Length;
            ClearFields();
        }

        private void FormatRow(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvProducts.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (r != null && (int)r["Stock"] < (int)r["MinStock"])
                e.CellStyle.BackColor = Color.MistyRose;
        }

        private void SelectProduct(int index)
        {
            if(index < 0) return;
            var r = (DataRowView)dgvProducts.Rows[index].DataBoundItem;
            selectedId = (int)r["ProductId"];
            txtProductId.Text = selectedId.ToString();
            txtName.Text = r["ProductName"].ToString();
            txtBrand.Text = r["Brand"].ToString();
            cmbCategory.SelectedValue = r["CategoryId"];
            nudPrice.Value = (decimal)r["Price"];
            nudStock.Value = (int)r["Stock"];
            nudMinStock.Value = (int)r["MinStock"];
            btnAdd.Enabled = false;
            btnUpdate.Enabled = btnDelete.Enabled = true;
        }

        private void ClearFields()
        {
            selectedId = 0;
            dgvProducts.ClearSelection();
            txtProductId.Clear();
            txtName.Clear();
            txtBrand.Clear();
            cmbCategory.SelectedIndex = -1;
            nudPrice.Value = nudStock.Value = 0;
            nudMinStock.Value = 5;
            btnUpdate.Enabled = btnDelete.Enabled = false;
            btnAdd.Enabled = true;
        }

        private void SaveProduct(int id)
        {
            if (txtName.Text.Trim() == "" || cmbCategory.SelectedIndex < 0 || nudPrice.Value <= 0)
            {
                MessageBox.Show(this,"Enter a product name, choose a category and set a positive price.");
                return;
            }
            try
            {
                if (!products.Save(id,txtName.Text.Trim(),txtBrand.Text.Trim(),(int)cmbCategory.SelectedValue,
                    nudPrice.Value,(int)nudStock.Value,(int)nudMinStock.Value))
                    MessageBox.Show(this,"Product unavailable. Refresh or sign in again.");
                txtSearch.Clear();
                chkLow.Checked = false;
                Reload();
            }
            catch(SqlException) { MessageBox.Show(this,"Could not save. Check the database connection."); }
        }

        private void DeleteProduct(object sender, EventArgs e)
        {
            if(selectedId == 0 || MessageBox.Show(this,"Delete product #" + selectedId + "?",
                "Confirm deletion",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                if(!products.Delete(selectedId)) MessageBox.Show(this,"Product unavailable.");
                Reload();
            }
            catch(SqlException ex)
            {
                MessageBox.Show(this, ex.Number == 547 ? "This product is referenced by an order or review and cannot be deleted." :
                    "Could not delete the product.");
            }
        }

        private void Sales(object sender, EventArgs e)
        {
            try { MarketDialogs.Sales(this); }
            catch(SqlException) { MessageBox.Show(this,"Cannot load the sales report."); }
        }

        private void Logout(object sender, EventArgs e)
        {
            if(MessageBox.Show(this,"Log out of ShopEase?","Logout",MessageBoxButtons.YesNo)==DialogResult.Yes) Close();
        }
    }
}
