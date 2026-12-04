using OliveBranchBakes.Branches.Mobile.Models;
using OliveBranchBakes.Branches.Mobile.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OliveBranchBakes.Branches.Mobile.Forms
{
    public partial class CustomerLogin : Form, INavigable
    {
        public event EventHandler<string> NavigationRequested;
        public event EventHandler CloseApplicationRequested;
        public CustomerLogin()
        {
            InitializeComponent();
            AppTheme.Apply(this);
        }

        private void buttonOpenOrdering_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPasswd.Text))
            {
                MessageBox.Show("Please enter both email and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (AccountService.Login(txtUserName.Text, txtPasswd.Text))
            {
                NavigationRequested?.Invoke(this, "CustomerOrdering");
            }
        }

        private void buttonContinueGuest_Click(object sender, EventArgs e)
        {
            AccountService.LoginAsGuest();
            NavigationRequested?.Invoke(this, "CustomerOrdering");
        }
    }
}
