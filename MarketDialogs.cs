using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    internal static class MarketDialogs
    {
        private static readonly Color Navy=Color.MidnightBlue;
        private static Form Window(string title)
        {
            var f=new Form {Text="ShopEase - "+title,BackColor=Color.White,Font=new Font("Segoe UI",10),
                StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,
                MaximizeBox=false,MinimizeBox=false,ClientSize=new Size(950,550)};
            f.Controls.Add(new Label {Text="    "+title,AutoEllipsis=true,BackColor=Navy,ForeColor=Color.White,
                Font=new Font("Segoe UI",15,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft,
                Bounds=new Rectangle(0,0,950,65)});
            return f;
        }

        private static T Put<T>(Control parent,T control,int x,int y,int w,int h=32) where T:Control
        {
            control.SetBounds(x,y,w,h);
            parent.Controls.Add(control);
            return control;
        }

        public static Button ActionButton(Control parent,string text,int x,int y,int w,Action click)
        {
            var b=Put(parent,new Button { Text=text,FlatStyle=FlatStyle.Flat,BackColor=Navy,
                ForeColor=Color.White,Cursor=Cursors.Hand },x,y,w,37);
            b.Click+=(s,e)=>{
                try {click();}
                catch(SqlException ex){
                    MessageBox.Show(parent.FindForm(),ex.Number==2627||ex.Number==2601 ?
                        "This name is already in use." : "Database operation failed. Refresh and try again.");
                }
                catch(UnauthorizedAccessException){ MessageBox.Show("Please sign in again."); }
            };
            return b;
        }

        private static DataGridView Table(Form f,int top,int height)
        {
            var g=Put(f,new DataGridView{ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,RowHeadersVisible=false,
                BorderStyle=BorderStyle.FixedSingle,BackgroundColor=Color.White,GridColor=Color.Gainsboro,
                EnableHeadersVisualStyles=false,ColumnHeadersHeight=36,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill},22,top,906,height);
            g.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(228,235,249);
            g.DefaultCellStyle.SelectionBackColor=Navy;
            g.RowTemplate.Height=34;
            return g;
        }

        public static void Categories(Form owner)
        {
            using(var f=Window("Manage categories"))
            {
                var grid=Table(f,85,314);
                var name=Put(f,new TextBox{MaxLength=50},22,427,301);
                var note=Put(f,new Label{ForeColor=Navy},22,488,900,43);
                int id=0;
                Action<string> load=message=>{
                    grid.DataSource=Marketplace.Categories();
                    grid.Columns["Category"].FillWeight=300;
                    grid.ClearSelection();
                    id=0;name.Clear();note.Text=message;
                };
                grid.SelectionChanged+=(s,e)=>{
                    if(grid.SelectedRows.Count==0){id=0;return;}
                    var row=grid.SelectedRows[0].DataBoundItem as DataRowView;
                    if(row==null)return;
                    id=(int)row["ID"];name.Text=row["Category"].ToString();
                };
                Action<int> save=key=>{
                    if(string.IsNullOrWhiteSpace(name.Text)){note.Text="Enter a category name.";return;}
                    if(key!=0 && key!=id)return;
                    if(Marketplace.SaveCategory(key,name.Text))load("Category saved.");
                    else note.Text="Could not save. Please refresh.";
                };
                ActionButton(f,"Add",342,421,104,()=>save(0));
                ActionButton(f,"Rename",456,421,112,()=>{if(id==0)note.Text="Select a category first.";else save(id);});
                ActionButton(f,"Delete",578,421,110,()=>{
                    if(id==0){note.Text="Select a category first.";return;}
                    var row=grid.SelectedRows[0];
                    if((int)row.Cells["Products"].Value>0){note.Text="Move products to another category before deleting this one.";return;}
                    if(MessageBox.Show(f,"Delete "+row.Cells["Category"].Value+"?","Confirm deletion",
                        MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)
                        load(Marketplace.RemoveCategory(id)?"Deleted.":"Category unavailable or in use.");
                });
                ActionButton(f,"Refresh",698,421,110,()=>load("List refreshed."));
                ActionButton(f,"Close",818,421,110,()=>f.Close());
                load("Type a name to add a category, or select a row to rename or delete it.");
                f.Shown+=(s,e)=>{grid.ClearSelection();id=0;name.Clear();name.Focus();};
                f.ShowDialog(owner);
            }
        }

        public static void Reviews(Form owner,int product,string title)
        {
            using(var f=Window("Reviews   /   "+title))
            {
                var grid=Table(f,83,258);
                var rows=Marketplace.Reviews(product);
                grid.DataSource=rows;
                grid.Columns["CustomerId"].Visible=false;
                grid.Columns["Comment"].FillWeight=260;
                grid.Columns["Posted"].DefaultCellStyle.Format="dd MMM yyyy";
                grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
                grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells;
                Put(f,new Label{Text="Your rating"},22,360,148);
                var score=Put(f,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},22,392,140);
                score.Items.AddRange(new object[]{"1 / 5","2 / 5","3 / 5","4 / 5","5 / 5"});
                Put(f,new Label{Text="Comment (optional, up to 300 characters)"},185,360,600);
                var comment=Put(f,new TextBox{Multiline=true,MaxLength=300,ScrollBars=ScrollBars.Vertical},185,392,557,95);
                foreach(DataRow row in rows.Rows)
                    if((int)row["CustomerId"]==Session.CurrentUser.UserId){
                        score.SelectedIndex=(int)row["Rating"]-1;comment.Text=row["Comment"].ToString();
                    }
                ActionButton(f,score.SelectedIndex<0?"Post review":"Update review",765,390,161,()=>{
                    if(score.SelectedIndex<0){MessageBox.Show(f,"Choose a rating from 1 to 5.");return;}
                    Marketplace.Rate(product,score.SelectedIndex+1,comment.Text);
                    f.DialogResult=DialogResult.OK;
                });
                ActionButton(f,"Close",765,447,161,()=>f.Close());
                Put(f,new Label{Text="One review per product. Your name and comment are visible to other customers.",ForeColor=Navy},22,507,900);
                f.ShowDialog(owner);
            }
        }

        public static void Sales(Form owner)
        {
            bool admin=Session.CurrentUser is SuperAdmin;
            using(var f=Window(admin?"Platform sales by shop":"Shop sales"))
            {
                Put(f,new Label{Text="From"},22,94,50);
                var start=Put(f,new DateTimePicker{Format=DateTimePickerFormat.Short,Value=new DateTime(DateTime.Today.Year,1,1)},80,89,158);
                Put(f,new Label{Text="Through"},264,94,82);
                var end=Put(f,new DateTimePicker{Format=DateTimePickerFormat.Short},348,89,158);
                var grid=Table(f,148,307);
                var summary=Put(f,new Label{ForeColor=Navy,Font=new Font("Segoe UI",11,FontStyle.Bold)},22,478,905,60);
                Action reload=()=>{
                    grid.DataSource=null;
                    if(start.Value.Date>end.Value.Date){summary.Text="The start date must be on or before the end date.";return;}
                    summary.Text="";
                    DataTable rows=Marketplace.Sales(start.Value,end.Value);
                    grid.DataSource=rows;
                    grid.Columns["Sales"].DefaultCellStyle.Format="N2";
                    decimal total=rows.Rows.Count==0?0:(decimal)rows.Compute("SUM(Sales)","");
                    summary.Text="Sales   Tk "+total.ToString("N2");
                    if(admin){
                        grid.Columns["Commission"].DefaultCellStyle.Format="N2";
                        decimal fees=rows.Rows.Count==0?0:(decimal)rows.Compute("SUM(Commission)","");
                        summary.Text+="      |      Commission (5%)   Tk "+fees.ToString("N2");
                    } else {
                        grid.Columns["Price"].DefaultCellStyle.Format="N2";
                        grid.Columns["Placed"].DefaultCellStyle.Format="dd MMM yyyy";
                        summary.Text+="      |      Orders   "+rows.DefaultView.ToTable(true,"OrderId").Rows.Count;
                    }
                };
                ActionButton(f,"Apply dates",531,84,145,reload);
                ActionButton(f,"All time",689,84,115,()=>{start.Value=new DateTime(1753,1,1);end.Value=DateTime.Today;reload();});
                ActionButton(f,"Close",815,84,113,()=>f.Close());
                reload();f.ShowDialog(owner);
            }
        }

        public static string Invoice(DataRowView order,DataTable lines)
        {
            var text=new StringBuilder();
            text.AppendLine("ShopEase   /   Invoice #"+order["OrderId"]);
            text.AppendLine(Session.CurrentUser.FullName+"   |   "+order["OrderDate"]);
            text.AppendLine(new string('-',75));
            text.AppendLine(String.Format("{0,-34}{1,8}{2,16}{3,17}","Product","Qty","Price (Tk)","Amount (Tk)"));
            decimal total=0;
            foreach(DataRow r in lines.Rows){
                string name=r["Product"].ToString();
                while(name.Length>33){text.AppendLine(name.Substring(0,33));name=name.Substring(33);}
                text.AppendLine(String.Format("{0,-34}{1,8}{2,16:N2}{3,17:N2}",name,r["Quantity"],r["Price"],r["Amount"]));
                text.AppendLine("  "+r["Shop"]);
                total+=(decimal)r["Amount"];
            }
            text.AppendLine(new string('-',75));
            text.AppendLine("Total   Tk "+total.ToString("N2"));
            return text.ToString();
        }

        public static void SaveInvoice(Form f,DataRowView order,DataTable lines)
        {
            if(order==null || lines==null || lines.Rows.Count==0)return;
            using(var dlg=new SaveFileDialog {Filter="Text file|*.txt",FileName="Invoice-"+order["OrderId"]+".txt"})
            {
                if(dlg.ShowDialog(f)!=DialogResult.OK)return;
                try {File.WriteAllText(dlg.FileName,Invoice(order,lines),Encoding.UTF8);}
                catch(IOException ex){MessageBox.Show(f,ex.Message);}
                catch(UnauthorizedAccessException){MessageBox.Show(f,"Choose a writable folder.");}
            }
        }
    }
}