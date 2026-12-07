using OliveBranchBakes.Branches.Montgomery.Forms;

namespace OliveBranchBakes
{
    public partial class AdminConsole : Form
    {
        public AdminConsole()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            BakeryTheme.ApplyTheme(this);

            //styling and centering main header
            label1.Font = new Font("Yu Gothic", 20F, FontStyle.Bold);
            label1.ForeColor = BakeryTheme.Grayish;
            label1.AutoSize = true;
            label1.Left = (this.ClientSize.Width - label1.Width) / 2;

            //same for application theme
            label2.Font = new Font("Yu Gothic", 13F, FontStyle.Bold);
            label2.ForeColor = BakeryTheme.Grayish;
            label2.AutoSize = true;
            label2.Left = (this.ClientSize.Width - label2.Width) / 2;
        }

        private void btnMontgomery_Click(object sender, EventArgs e)
        {
            var branchForm = new OliveBranchBakes.Branches.Montgomery.Forms.WelcomeForm();
            branchForm.Show();
            this.Hide();
        }

        private void btnHuntsville_Click(object sender, EventArgs e)
        {
            var branchForm = new OliveBranchBakes.Branches.Huntsville.Forms.WelcomeForm();
            branchForm.Show();
            this.Hide();
        }

        private void btnMobile_Click(object sender, EventArgs e)
        {
            var branchForm = new OliveBranchBakes.Branches.Mobile.Forms.MainForm();
            branchForm.Show();
            this.Hide();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            frmLogin loginForm = new frmLogin();
            loginForm.Show();
            this.Close();
        }
    }
}
