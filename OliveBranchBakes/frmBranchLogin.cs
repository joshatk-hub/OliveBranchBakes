using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OliveBranchBakes
{
    public partial class frmBranchLogin : Form
    {
        public frmBranchLogin()
        {
            InitializeComponent();
        }
        private const string HuntsvilleAdminUser = "Hadmin";
        private const string HuntsvilleAdminPass = "huntsville123";

        private const string MobileAdminUser = "Mobileadmin";
        private const string MobileAdminPass = "mobile123";

        private const string MontgomeryAdminUser = "Madmin";
        private const string MontgomeryAdminPass = "montgomery123";
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Form console = new AdminConsole();
            console.Show();
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (textBoxUser.Text == HuntsvilleAdminUser && textBoxPass.Text == HuntsvilleAdminPass)
            {
                Form location = new OliveBranchBakes.Branches.Huntsville.Forms.WelcomeForm();
                location.Show();
                this.Close();
            }
            else if (textBoxUser.Text == MobileAdminUser && textBoxPass.Text == MobileAdminPass)
            {
                Form location = new OliveBranchBakes.Branches.Mobile.Forms.MainForm();
                location.Show();
                this.Close();
            }
            else if (textBoxUser.Text == MontgomeryAdminUser && textBoxPass.Text == MontgomeryAdminPass)
            {
                Form location = new OliveBranchBakes.Branches.Montgomery.Forms.WelcomeForm();
                location.Show();
                this.Close();
            }
            else
            {
                labelError.Text = "Invalid username or password";
            }
        }
    }
}
