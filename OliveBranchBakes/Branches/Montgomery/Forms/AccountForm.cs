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
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
            BakeryTheme.ApplyTheme(this);
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter a name and phone number to create or update an account.", "Validation Check");
                return;
            }

            MessageBox.Show("Profile and allergy preferences saved! Proceeding to your order...", "Account Saved");

            CustomerOrderForm orderForm = new CustomerOrderForm();
            orderForm.FormClosed += (s, args) =>
            {
                Form welcome = Application.OpenForms["WelcomeForm"];
                if (welcome != null) welcome.Show();
            };
            orderForm.Show();

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
