namespace OliveBranchBakes
{
    public partial class AdminConsole : Form
    {
        public AdminConsole()
        {
            InitializeComponent();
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
    }
}
