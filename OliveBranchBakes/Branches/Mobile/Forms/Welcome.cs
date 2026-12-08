using OliveBranchBakes.Branches.Mobile.Models;

namespace OliveBranchBakes.Branches.Mobile.Forms
{
    public partial class Welcome : Form, INavigable
    {
        public event EventHandler<string> NavigationRequested;
        public event EventHandler CloseApplicationRequested;
        public Welcome()
        {
            InitializeComponent();
            label6.Text = $"{DateTime.Now.ToShortDateString()}{Environment.NewLine}{DateTime.Now.ToShortTimeString()}";
            AppTheme.Apply(this);
        }

        private void buttonOpenCustomerLogin_Click(object sender, EventArgs e)
        {
            NavigationRequested?.Invoke(this, "CustomerLogin");
        }

        private void buttonBackToConsole_Click(object sender, EventArgs e)
        {
            var console = new OliveBranchBakes.AdminConsole();
            console.Show();
            CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
