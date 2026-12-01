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
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;
            lblTitle.Top = 45;
            lblTitle.Left = (this.ClientSize.Width - lblTitle.Width) / 2;

            lblSubtitle.Font = BakeryTheme.SubHeaderFont;
            lblSubtitle.ForeColor = BakeryTheme.WarmBrown;
            lblSubtitle.Top = 95;
            lblSubtitle.Left = (this.ClientSize.Width - lblSubtitle.Width) / 2;

            btnStartOrder.BackColor = BakeryTheme.OliveGreen;
            btnStartOrder.ForeColor = Color.White;
            btnStartOrder.Font = BakeryTheme.ButtonFont;

            btnCustomerAccount.BackColor = BakeryTheme.WarmBrown;
            btnCustomerAccount.ForeColor = Color.White;
            btnCustomerAccount.Font = BakeryTheme.ButtonFont;

            btnProjectInfo.BackColor = BakeryTheme.LightBeige;
            btnProjectInfo.ForeColor = BakeryTheme.WarmBrown;
            btnProjectInfo.Font = BakeryTheme.ButtonFont;

            btnAdminPortal.BackColor = BakeryTheme.HoneyGold;
            btnAdminPortal.ForeColor = BakeryTheme.WarmBrown;
            btnAdminPortal.Font = BakeryTheme.ButtonFont;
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
