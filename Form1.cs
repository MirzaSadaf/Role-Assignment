using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShopEase.Data;

namespace ShopEase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                object users = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users");

                object shops = DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Shops");

                MessageBox.Show(
                    "Database Connected Successfully!\n" +
                    "Total Users: " + users + "\n" +
                    "Total Shops: " + shops);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
