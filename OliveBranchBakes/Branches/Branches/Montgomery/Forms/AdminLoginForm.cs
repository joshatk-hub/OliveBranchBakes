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
    public partial class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;

            lblUsername.Font = BakeryTheme.BodyFont;
            lblUsername.ForeColor = BakeryTheme.WarmBrown;

            lblPassword.Font = BakeryTheme.BodyFont;
            lblPassword.ForeColor = BakeryTheme.WarmBrown;

            btnLogin.BackColor = BakeryTheme.OliveGreen;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = BakeryTheme.ButtonFont;

            btnCancel.BackColor = BakeryTheme.WarmBrown;
            btnCancel.ForeColor = Color.White;
            btnCancel.Font = BakeryTheme.ButtonFont;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter admin credentials.", "Login Required");
                return;
            }

            this.Hide();
            AdminConsoleForm console = new AdminConsoleForm();
            console.FormClosed += (s, args) => this.Close();
            console.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
