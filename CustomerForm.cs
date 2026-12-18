using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly Customer customer;
        private readonly CustomerRepository repo = new CustomerRepository();
        private readonly List<CartLine> cart = new List<CartLine>();
        private DataTable catalog;
        private bool loading;
        private readonly ComboBox ratingFilter=new ComboBox { Name="cmbRating",DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(224,179,150,28) };
        private readonly DateTimePicker since=new DateTimePicker { Name="dtFrom",Format=DateTimePickerFormat.Short,ShowCheckBox=true,Bounds=new Rectangle(478,179,152,28) };
        private readonly DateTimePicker through=new DateTimePicker { Name="dtTo",Format=DateTimePickerFormat.Short,ShowCheckBox=true,Bounds=new Rectangle(669,179,152,28) };

        public CustomerForm()
        {
            InitializeComponent();
            lblCount.Width=191;
            Controls.AddRange(new Control[]{ratingFilter,since,through,
                new Label{Text="Added from",Bounds=new Rectangle(383,182,93,25)},
                new Label{Text="to",Bounds=new Rectangle(639,182,27,25)}});
            ratingFilter.Items.AddRange(new object[]{"All ratings","1 star or higher","2 stars or higher","3 stars or higher","4 stars or higher","5 stars"});
            ratingFilter.SelectedIndex=0;
            since.Checked=through.Checked=false;
            Shown+=(sender,args)=>{since.Checked=false;through.Checked=false;Filter(this,EventArgs.Empty);};
            ratingFilter.SelectedIndexChanged+=Filter;
            since.ValueChanged+=Filter;
            through.ValueChanged+=Filter;
            var reviews=MarketDialogs.ActionButton(this,"Reviews",865,173,132,()=>{
                var row=Selected();
                if(row==null){lblMessage.Text="Select a product first.";return;}
                MarketDialogs.Reviews(this,(int)row["ProductId"],row["Product"].ToString());
                Reload();
            });
            reviews.Name="btnReviews";
            cmbPrice.Items.AddRange(new object[] {"All prices","Under 1,000","1,000 - 5,000","Above 5,000"});
            cmbSort.Items.AddRange(new object[] {"Product name","Price: Low to High","Price: High to Low","Most in stock","Top Rated"});
            cmbPrice.SelectedIndex = cmbSort.SelectedIndex = 0;
            txtSearch.TextChanged += Filter;
            cmbCategory.SelectedIndexChanged += Filter;
            cmbPrice.SelectedIndexChanged += Filter;
            cmbSort.SelectedIndexChanged += Filter;
            chkInStock.CheckedChanged += Filter;
            btnReset.Click += (s,e) => {
                ratingFilter.SelectedIndex=0; since.Checked=through.Checked=false; txtSearch.Clear();
                cmbPrice.SelectedIndex = cmbSort.SelectedIndex = 0;
                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
                chkInStock.Checked = false;
            };
            btnRefresh.Click += (s,e) => Reload();
            btnLogout.Click += (s,e) => Close();
            btnAdd.Click += (s,e) => AddProduct();
            btnCart.Click += (s,e) => ShowCart();
            btnCheckout.Click += (s,e) => ShowCart();
            btnOrders.Click += (s,e) => History();
            dgvProducts.SelectionChanged += (s,e) => Selection();
            dgvProducts.CellFormatting += (s,e) => {
                if(e.RowIndex<0) return;
                var r = dgvProducts.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if(r != null && (int)r["Stock"]==0) e.CellStyle.ForeColor = Color.Maroon;
            };
            Style(dgvProducts);
            FormClosing += (s,e) => {
                if (cart.Count > 0 && e.CloseReason == CloseReason.UserClosing)
                    e.Cancel = !Confirm(this,"Log out and discard the items in your cart?");
            };
        }

        public CustomerForm(Customer customer) : this()
        {
            this.customer = customer;
            lblWelcome.Text = "Welcome, " + customer.FullName;
            Text = "ShopEase - Customer Dashboard";
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            if(customer == null || Session.CurrentUser != customer) { Close(); return; }
            Reload();
            UpdateCart();
        }

        private void Reload()
        {
            loading = true;
            try
            {
                string category = cmbCategory.Text;
                catalog = repo.Catalog();
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("All categories");
                foreach (string name in catalog.Rows.Cast<DataRow>().Select(r=>r["Category"].ToString()).Distinct().OrderBy(x=>x))
                    cmbCategory.Items.Add(name);
                cmbCategory.SelectedIndex = Math.Max(0,cmbCategory.Items.IndexOf(category));
            }
            catch(SqlException)
            {
                catalog = null;
                dgvProducts.DataSource = null;
                btnAdd.Enabled = false;
                lblCount.Text = "Catalog unavailable. Click Refresh to retry.";
            }
            finally { loading=false; }
            Filter(this,EventArgs.Empty);
        }

        private void Filter(object sender, EventArgs e)
        {
            if(loading || catalog==null) return;
            if(since.Checked && through.Checked && since.Value.Date>through.Value.Date)
            {
                dgvProducts.DataSource=null;
                lblCount.Text="Invalid date range";
                lblMessage.Text="Choose a start date on or before the end date.";
                btnAdd.Enabled=false;
                return;
            }
            var result = catalog.Clone();
            foreach(DataRow r in catalog.Rows)
            {
                if((decimal)r["Rating"] < ratingFilter.SelectedIndex) continue;
                DateTime added=(DateTime)r["AddedOn"];
                if((since.Checked && added<since.Value.Date) || (through.Checked && added>through.Value.Date))continue;
                if(chkInStock.Checked && (int)r["Stock"]==0) continue;
                if(cmbCategory.SelectedIndex>0 && cmbCategory.Text!=r["Category"].ToString()) continue;
                decimal price=(decimal)r["Price"];
                if(cmbPrice.SelectedIndex==1 && price>=1000) continue;
                if(cmbPrice.SelectedIndex==2 && (price<1000 || price>5000)) continue;
                if(cmbPrice.SelectedIndex==3 && price<=5000) continue;
                string text=string.Join(" ",r["Product"],r["Brand"],r["Shop"]);
                if(text.IndexOf(txtSearch.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0) result.ImportRow(r);
            }
            string[] sorts={"Product ASC","Price ASC, Product","Price DESC, Product","Stock DESC, Product","Rating DESC, Product"};
            result.DefaultView.Sort=sorts[Math.Max(0,cmbSort.SelectedIndex)];
            dgvProducts.DataSource=result.DefaultView;
            dgvProducts.Columns["ProductId"].Visible=false;
            dgvProducts.Columns["AddedOn"].HeaderText="Added";
            dgvProducts.Columns["AddedOn"].DefaultCellStyle.Format="dd MMM yyyy";
            dgvProducts.Columns["Rating"].HeaderText="Rating / 5";
            dgvProducts.Columns["Rating"].DefaultCellStyle.Format="0.0;-0.0;'Unrated'";
            dgvProducts.Columns["Product"].FillWeight=180;
            dgvProducts.Columns["Price"].HeaderText="Price (Tk)";
            dgvProducts.Columns["Price"].DefaultCellStyle.Format="N2";
            lblCount.Text=result.Rows.Count==0 ? "No matching products" :
                "Products     " + result.Rows.Count + " of " + catalog.Rows.Count;
            Selection();
        }

        private DataRowView Selected()
        {
            return dgvProducts.CurrentRow==null ? null : dgvProducts.CurrentRow.DataBoundItem as DataRowView;
        }

        private void Selection()
        {
            var row=Selected();
            btnAdd.Enabled=row!=null && (int)row["Stock"]>0;
            nudQuantity.Value=1;
            lblMessage.Text=row==null ? "Try changing the filters." :
                row["Product"]+"   |   "+(btnAdd.Enabled ? row["Stock"]+" available" : "Out of stock");
        }

        private void AddProduct()
        {
            var r=Selected();
            if(r==null) return;
            int id=(int)r["ProductId"];
            var line=cart.Find(x=>x.ProductId==id);
            if(line!=null && (line.Price!=(decimal)r["Price"] || line.Product!=r["Product"].ToString()))
            { lblMessage.Text="Remove the old item from your cart before adding its new listing."; return; }
            int qty=(int)nudQuantity.Value+(line==null ? 0 : line.Quantity);
            if(qty>(int)r["Stock"]) { lblMessage.Text="Not enough stock for that quantity, including items already in your cart."; return; }
            if(line==null)
            {
                line=new CartLine { ProductId=id, Product=r["Product"].ToString(),
                    Shop=r["Shop"].ToString(), Price=(decimal)r["Price"] };
                cart.Add(line);
            }
            line.Quantity=qty;
            UpdateCart();
            lblMessage.Text=line.Product+" added. Cart total   Tk "+Total();
        }

        private string Total() { return cart.Sum(x=>x.Amount).ToString("N2"); }
        private void UpdateCart()
        {
            btnCart.Text="Cart ("+cart.Sum(x=>(long)x.Quantity)+")";
            btnCheckout.Enabled=cart.Count>0;
        }

        private static bool Confirm(Form f,string message)
        {
            return MessageBox.Show(f,message,"ShopEase",MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }

        private static void Style(DataGridView g)
        {
            g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            g.ColumnHeadersHeight=37;
            g.RowTemplate.Height=36;
            g.EnableHeadersVisualStyles=false;
            g.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(228,235,249);
            g.ColumnHeadersDefaultCellStyle.ForeColor=Color.MidnightBlue;
            g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(48,71,143);
            g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(246,248,253);
        }

        private static DataGridView Grid(int height)
        {
            var g=new DataGridView { Dock=DockStyle.Top,Height=height,ReadOnly=true,
                MultiSelect=false,RowHeadersVisible=false,AllowUserToAddRows=false,
                AllowUserToDeleteRows=false,BackgroundColor=Color.White,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect };
            Style(g);
            return g;
        }

        private static Form Dialog(string title)
        {
            return new Form { Text="ShopEase - "+title, ClientSize=new Size(880,518),
                StartPosition=FormStartPosition.CenterParent,BackColor=Color.White,
                Font=new Font("Segoe UI",10),FormBorderStyle=FormBorderStyle.FixedDialog,
                MinimizeBox=false,MaximizeBox=false };
        }

        private static Label Heading(string text)
        {
            return new Label { Text="    "+text,Dock=DockStyle.Top,Height=58,
                BackColor=Color.MidnightBlue,ForeColor=Color.White,
                Font=new Font("Segoe UI",12,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft };
        }

        private void ShowCart()
        {
            using(var f=Dialog("Shopping cart"))
            {
                var g=Grid(330);
                var title=Heading("");
                var bar=new FlowLayoutPanel {Dock=DockStyle.Bottom,Height=76,Padding=new Padding(10)};
                f.Controls.Add(bar); f.Controls.Add(g); f.Controls.Add(title);
                var qty=new NumericUpDown {Minimum=1,Maximum=1000000,Width=84,Margin=new Padding(8,10,8,0)};
                bar.Controls.Add(qty);
                Func<string,Button> action=text=>{
                    var button=new Button {Text=text,Width=143,Height=40,FlatStyle=FlatStyle.Flat,ForeColor=Color.MidnightBlue};
                    bar.Controls.Add(button); return button;
                };
                var change=action("Update quantity");
                var remove=action("Remove");
                var clear=action("Clear cart");
                var back=action("Keep shopping");
                var pay=action("Place order");
                pay.BackColor=Color.MidnightBlue; pay.ForeColor=Color.White;
                Func<CartLine> current=()=>g.CurrentRow==null ? null : g.CurrentRow.DataBoundItem as CartLine;
                g.SelectionChanged+=(s,e)=>{if(current()!=null)qty.Value=current().Quantity;};
                Action bind=()=>{
                    UpdateCart();
                    g.DataSource=cart.ToList();
                    if(g.Columns.Contains("ProductId")){
                        g.Columns["ProductId"].Visible=false;
                        g.Columns["Product"].FillWeight=170;
                        g.Columns["Price"].DefaultCellStyle.Format="N2";
                        g.Columns["Amount"].DefaultCellStyle.Format="N2";
                    }
                    title.Text=cart.Count==0 ? "    Your cart is empty" : "    Shopping cart     /     Total   Tk "+Total();
                    change.Enabled=remove.Enabled=clear.Enabled=pay.Enabled=qty.Enabled=cart.Count>0;
                };
                change.Click+=(s,e)=>{
                    CartLine line=current(); if(line==null)return;
                    var row=catalog==null ? null : catalog.Rows.Cast<DataRow>().FirstOrDefault(r=>(int)r["ProductId"]==line.ProductId);
                    if(row==null || (int)row["Stock"]<qty.Value){MessageBox.Show(f,"Quantity unavailable. Refresh the catalog.");return;}
                    line.Quantity=(int)qty.Value; bind();
                };
                remove.Click+=(s,e)=>{cart.Remove(current());bind();};
                clear.Click+=(s,e)=>{if(Confirm(f,"Clear all cart items?")){cart.Clear();bind();}};
                back.Click+=(s,e)=>f.Close();
                pay.Click+=(s,e)=>{
                    if(!Confirm(f,"Place this order for Tk "+Total()+"?"))return;
                    int order;
                    try { order=repo.Checkout(cart); }
                    catch(InvalidOperationException ex){MessageBox.Show(f,ex.Message);Reload();return;}
                    catch(SqlException){MessageBox.Show(f,"Could not confirm the order. Check My Orders before retrying.");return;}
                    cart.Clear(); UpdateCart(); f.Close(); Reload();
                    lblMessage.Text="Order #"+order+" placed. You can view it in My Orders.";
                    History(order);
                };
                bind();
                f.ShowDialog(this);
            }
        }

        private void History(int order=0)
        {
            try
            {
                using(var f=Dialog("My orders"))
                {
                    var list=Grid(150);
                    var items=Grid(245);
                    var title=Heading("My orders");
                    var invoice=Heading("Select an order");
                    f.Controls.Add(items); f.Controls.Add(invoice); f.Controls.Add(list); f.Controls.Add(title);
                    var export=MarketDialogs.ActionButton(title,"Save invoice (.txt)",674,10,183,()=>{
                        if(list.CurrentRow!=null)
                            MarketDialogs.SaveInvoice(f,list.CurrentRow.DataBoundItem as DataRowView,items.DataSource as DataTable);
                    });
                    export.Enabled=false;
                    var orders=repo.Orders();
                    if(orders.Rows.Count==0)invoice.Text="    You have no orders yet.";
                    Action show=()=>{
                        if(list.CurrentRow==null)return;
                        var row=(DataRowView)list.CurrentRow.DataBoundItem;
                        int id=(int)row["OrderId"];
                        try {
                            export.Enabled=false; items.DataSource=repo.Items(id);
                            items.Columns["Price"].DefaultCellStyle.Format="N2";
                            items.Columns["Amount"].DefaultCellStyle.Format="N2";
                            items.Columns["Product"].FillWeight=175;
                            export.Enabled=true; invoice.Text=string.Format("    Invoice #{0}     /     {1}     /     Total   Tk {2:N2}",id,customer.FullName,row["TotalAmount"]);
                        } catch(SqlException){items.DataSource=null;invoice.Text="    Cannot load invoice details.";}
                    };
                    list.DataSource=orders;
                    list.Columns["OrderId"].HeaderText="Order";
                    list.Columns["OrderDate"].HeaderText="Placed on";
                    list.Columns["TotalAmount"].HeaderText="Total (Tk)";
                    list.Columns["TotalAmount"].DefaultCellStyle.Format="N2";
                    f.Shown+=(s,e)=>{
                        foreach(DataGridViewRow row in list.Rows)
                            if((int)row.Cells["OrderId"].Value==order)list.CurrentCell=row.Cells[0];
                        list.SelectionChanged+=(a,b)=>show(); show();
                    };
                    f.ShowDialog(this);
                }
            }
            catch(SqlException){MessageBox.Show(this,"Cannot load order history. Check the connection.");}
        }
    }
}










