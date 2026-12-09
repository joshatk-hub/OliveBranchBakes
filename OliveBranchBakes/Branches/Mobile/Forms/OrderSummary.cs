using OliveBranchBakes.Branches.Mobile.Models;
using OliveBranchBakes.Branches.Mobile.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace OliveBranchBakes.Branches.Mobile.Forms
{
    public partial class OrderSummary : Form, INavigable
    {
        public event EventHandler<string> NavigationRequested;
        public event EventHandler CloseApplicationRequested;
        public OrderSummary()
        {
            InitializeComponent();
            AppTheme.Apply(this);

            listViewSummary.Columns.Add("Item", 1500);
            listViewSummary.Columns.Add("Price", 300);

            foreach (var orderLine in OrderService.CurrentOrder)
            {
                listViewSummary.Items.Add(new ListViewItem(new string[] { orderLine.Item.Name, orderLine.Item.Price.ToString("C") }));
            }
            decimal subtotal = OrderService.CurrentOrder.Sum(ol => ol.Item.Price * ol.Quantity);
            decimal discount = PricingService.GetDiscount(subtotal);
            labelSubtotal.Text = $"{(subtotal - discount):C}";
            if (discount > 0)
            {
                labelDiscount.Text = $"{discount:C} discount applied";
            }
            else
            {
                labelDiscount.Text = "";
            }
        }

        private void buttonBackToStart_Click(object sender, EventArgs e)
        {
            var console = new OliveBranchBakes.AdminConsole();
            console.Show();
            CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonPlaceOrder_Click(object sender, EventArgs e)
        {
            PickupTime pickupTime;

            try
            {
                pickupTime = new PickupTime
                {
                    PickupDateTime = DateTime.ParseExact(
                        $"{txtDate.Text} {txtTime.Text}",
                        "MM/dd/yyyy hh:mm tt",
                        CultureInfo.InvariantCulture
                    )
                };
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Invalid pickup date or time format. Use MM/dd/yyyy and hh:mm AM/PM",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (SchedulingService.ValidatePickupTime(pickupTime))
            {
                var order = new Order
                {
                    Lines = new List<OrderLine>(OrderService.CurrentOrder),
                    PickupTime = pickupTime,
                    Customer = AccountService.CurrentUser
                };

                OrderService.OrdersMaster.Add(order);
                OrderService.CurrentOrder.Clear();

                MessageBox.Show(
                    "Order placed successfully!",
                    "Order Confirmation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                NavigationRequested?.Invoke(this, "CustomerOrdering");
            }
            else
            {
                MessageBox.Show(
                    "Please choose a pickup time in the future and during our operating hours. We are closed Mondays, open Sunday 7:00 a.m. to 1:00 p.m., other days 7:00 a.m. to 5:30 p.m.",
                    "Closed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
