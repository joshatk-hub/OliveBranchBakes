using OliveBranchBakes.Branches.Huntsville.Forms;

namespace OliveBranchBakes.Branches.Huntsville.Forms
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            CustomerOrdering newform = new CustomerOrdering();
            newform.Show();
        }

        private void btnAdminPortal_Click(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            adminLogin.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var console = new OliveBranchBakes.AdminConsole();
            console.Show();
            this.Close();
        }
    }
}
