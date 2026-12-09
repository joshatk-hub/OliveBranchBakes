using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using OliveBranchBakes.Branches.Mobile.Models;
using OliveBranchBakes.Branches.Mobile.Services;

namespace OliveBranchBakes.Branches.Mobile.Forms
{
    public partial class CustomerOrdering : Form, INavigable
    {
        public event EventHandler<string> NavigationRequested;
        public event EventHandler CloseApplicationRequested;
        public CustomerOrdering()
        {
            InitializeComponent();
            AppTheme.Apply(this);

            labelGreeting.Text = $"Good {(DateTime.Now.Hour < 12 ? "Morning" : DateTime.Now.Hour < 18 ? "Afternoon" : "Evening")}, {AccountService.CurrentUser.Name}";

            listViewProducts.Columns.Add("Item", 500);
            listViewProducts.Columns.Add("Description", 600);
            listViewProducts.Columns.Add("Price", 300);
            listViewProducts.Columns.Add("Allergies", 400);

            comboCategory.DataSource = MenuService.categoriesMaster;
            comboCategory.DisplayMember = "Name";
            comboCategory.SelectedIndex = 0;
            foreach (var item in MenuService.menuListMaster)
            {
                listViewProducts.Items.Add(new ListViewItem(new string[] { item.Name, item.Description, item.Price.ToString("C"), item.Allergies }));
            }
        }

        private void listViewProducts_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            string productName = e.Item.Text;

            if (!e.Item.Checked && OrderService.cartMaster.Any(p => p.Name == productName))
            {
                OrderService.cartMaster.RemoveAll(p => p.Name == productName);
            }
            else if (e.Item.Checked && !OrderService.cartMaster.Any(p => p.Name == productName))
            {
                var menuItem = MenuService.menuListMaster.Find(m => m.Name == productName);

                if (menuItem != null)
                {
                    OrderService.cartMaster.Add(menuItem);
                }
            }

            labelCartCount.Text =
                $"{OrderService.cartMaster.Count} ({OrderService.cartMaster.Sum(x => x.Price):C})";
        }

        private void comboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            listViewProducts.Items.Clear();
            foreach (var item in MenuService.menuListMaster)
            {
                if ((item.CategoryId == comboCategory.SelectedIndex || comboCategory.SelectedIndex == 0) && item.IsInSeason)
                {
                    if (OrderService.cartMaster.Any(p => p.Name == item.Name))
                    {
                        var listViewItem = new ListViewItem(new string[] { item.Name, item.Description, item.Price.ToString("C"), item.Allergies });
                        listViewItem.Checked = true;
                        listViewProducts.Items.Add(listViewItem);
                    }
                    else
                    {
                        listViewProducts.Items.Add(new ListViewItem(new string[] { item.Name, item.Description, item.Price.ToString("C"), item.Allergies }));
                    }
                }
            }
        }

        private void buttonOrder_Click(object sender, EventArgs e)
        {
            if (listViewProducts.CheckedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one item to order.", "No Items Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OrderService.CurrentOrder.Clear();
            foreach (ListViewItem item in listViewProducts.CheckedItems)
            {
                var menuItem = MenuService.menuListMaster.First(m => m.Name == item.Text);
                OrderService.CurrentOrder.Add(new OrderLine { Item = menuItem, Quantity = 1 });
            }
            NavigationRequested?.Invoke(this, "OrderSummary");
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            NavigationRequested?.Invoke(this, "Welcome");
        }
    }
}
