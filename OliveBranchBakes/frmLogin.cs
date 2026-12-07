using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OliveBranchBakes.Branches.Montgomery.Forms;

namespace OliveBranchBakes
{
    public partial class frmLogin : Form
    {
        //temp login credentials

        private const string AdminUser = "admin";
        private const string AdminPass = "olive123";

        public frmLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            lblError.Text = "";
            BakeryTheme.ApplyTheme(this);

            // Main text manipulation
            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.AutoSize = true;
            lblTitle.Top = 28;
            lblTitle.Left = (this.ClientSize.Width - lblTitle.Width) / 2;

            // put logo on left side cented up
            picLogo.Size = new Size(150, 150);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.Left = 50;

            int groupTop = lblUsername.Top;
            int groupBottom = btnLogIn.Bottom;
            int groupCenterY = groupTop + ((groupBottom - groupTop) / 2);
            picLogo.Top = groupCenterY - (picLogo.Height / 2);

            //moving labels above textboxes so there's no overlap
            lblUsername.Top = txtUsername.Top - lblUsername.Height - 4;
            lblPassword.Top = txtPassword.Top - lblPassword.Height - 4;

            //centered error label below everything when entering incorrect creds
            lblError.AutoSize = true;
            lblError.Top = btnLogIn.Bottom + 15;
            lblError.Left = txtUsername.Left + (txtUsername.Width - lblError.Width) / 2;
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == AdminUser && txtPassword.Text == AdminPass)
            {
                lblError.Text = "";
                AdminConsole console = new AdminConsole();
                console.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "Invalid admin username or password.";
                lblError.AutoSize = true;
                lblError.Top = btnLogIn.Bottom + 15;
                lblError.Left = btnLogIn.Left + ((btnExit.Right - btnLogIn.Left) - lblError.Width) / 2;

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
