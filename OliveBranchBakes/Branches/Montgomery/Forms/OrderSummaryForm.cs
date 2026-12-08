using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OliveBranchBakes.Branches.Montgomery.Forms
{
    public partial class OrderSummaryForm : Form
    {
        public OrderSummaryForm()
        {
            InitializeComponent();
            LoadPrototypeSummary();
            BakeryTheme.ApplyTheme(this);
        }

        //Placeholder values just to show that it works, will update later on
        private void LoadPrototypeSummary()
        {
            lstOrderReview.Items.Add("1x Rosemary Sea Salt Focaccia — $8.00");
            lstOrderReview.Items.Add("1x Artisan Sourdough Boule — $9.50");
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thank you! Your order has been placed with Olive Branch Bakes.", "Order Confirmed");
            this.Close();
        }

        private void btnBackToEdit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
