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
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            BakeryTheme.ApplyTheme(this);

            //back to console button alterations
            btnBackToConsole.Height = btnAdminPortal.Height;
            btnBackToConsole.Width = 220;
            btnBackToConsole.Top = btnAdminPortal.Top;
            btnBackToConsole.Left = (this.ClientSize.Width - btnBackToConsole.Width) / 2;
            btnBackToConsole.Font = BakeryTheme.ButtonFont;
        }

        private void btnStartOrder_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerOrderForm orderForm = new CustomerOrderForm();
            orderForm.FormClosed += (s, args) => this.Show();
            orderForm.Show();
        }

        private void btnCustomerAccount_Click(object sender, EventArgs e)
        {
            this.Hide();
            AccountForm accountForm = new AccountForm();
            accountForm.FormClosed += (s, args) =>
            {
                if (Application.OpenForms["CustomerOrderForm"] == null)
                {
                    this.Show();
                }
            };
            accountForm.Show();
        }

        private void btnAdminPortal_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminLoginForm adminLogin = new AdminLoginForm();
            adminLogin.FormClosed += (s, args) => this.Show();
            adminLogin.Show();
        }

        private void btnProjectInfo_Click(object sender, EventArgs e)
        {
            this.Hide();
            MontgomeryForm infoForm = new MontgomeryForm();
            infoForm.FormClosed += (s, args) => this.Show();
            infoForm.Show();
        }

        private void btnBackToConsole_Click(object sender, EventArgs e)
        {
            var console = new OliveBranchBakes.AdminConsole();
            console.Show();
            this.Close();
        }
    }
}
