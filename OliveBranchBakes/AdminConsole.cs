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
    }
}
