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
    public partial class CustomerOrderForm : Form
    {
        private decimal currentTotal = 0.00m;

        public CustomerOrderForm()
        {
            InitializeComponent();
            ApplyTheme();
            LoadCatalog();
        }

        private void CustomerOrderForm_Load(object sender, EventArgs e)
        {
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblHeader.Font = BakeryTheme.HeaderFont;
            lblHeader.ForeColor = BakeryTheme.WarmBrown;

            pnlAllergyNotice.BackColor = BakeryTheme.LightBeige;
            lblAllergyWarning.Font = BakeryTheme.ButtonFont;
            lblAllergyWarning.ForeColor = BakeryTheme.DangerAlert;

            lblMenuTitle.Font = BakeryTheme.SubHeaderFont;
            lblMenuTitle.ForeColor = BakeryTheme.WarmBrown;

            lblTrayTitle.Font = BakeryTheme.SubHeaderFont;
            lblTrayTitle.ForeColor = BakeryTheme.WarmBrown;

            lblSubtotal.Font = BakeryTheme.SubHeaderFont;
            lblSubtotal.ForeColor = BakeryTheme.WarmBrown;

            btnAddToCart.BackColor = BakeryTheme.OliveGreen;
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Font = BakeryTheme.ButtonFont;

            btnProceed.BackColor = BakeryTheme.OliveGreen;
            btnProceed.ForeColor = Color.White;
            btnProceed.Font = BakeryTheme.ButtonFont;

            btnBack.BackColor = BakeryTheme.WarmBrown;
            btnBack.ForeColor = Color.White;
            btnBack.Font = BakeryTheme.ButtonFont;
        }

        private void LoadCatalog()
        {
            lstMenu.Items.Add("Rosemary Sea Salt Focaccia - $8.00");
            lstMenu.Items.Add("Artisan Sourdough Boule - $9.50");
            lstMenu.Items.Add("Honey Butter Cinnamon Rolls (4pk) - $12.00");
            lstMenu.Items.Add("Pecan Sticky Buns [Contains Nuts] - $13.50");
            lstMenu.Items.Add("Rustic Baguette - $4.50");
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (lstMenu.SelectedItem == null)
            {
                MessageBox.Show("Please select a bakery item first.", "Selection Needed");
                return;
            }

            string selected = lstMenu.SelectedItem.ToString();
            int qty = (int)numQuantity.Value;
            lstTray.Items.Add($"{qty}x {selected}");

            currentTotal += 8.50m * qty;
            lblSubtotal.Text = $"Estimated Total: ${currentTotal:F2}";
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            if (lstTray.Items.Count == 0)
            {
                MessageBox.Show("Please add at least one item to your tray.", "Empty Tray");
                return;
            }

            this.Hide();
            OrderSummaryForm summary = new OrderSummaryForm();
            summary.FormClosed += (s, args) => this.Show();
            summary.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
