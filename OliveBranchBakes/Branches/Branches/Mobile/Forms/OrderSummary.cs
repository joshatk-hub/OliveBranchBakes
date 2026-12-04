using OliveBranchBakes.Branches.Mobile.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace OliveBranchBakes.Branches.Mobile.Forms
{
    public partial class OrderSummary : Form, INavigable
    {
        public event EventHandler<string> NavigationRequested;
        public event EventHandler CloseApplicationRequested;
        public OrderSummary()
        {
            InitializeComponent();
            AppTheme.Apply(this);
        }

        private void buttonBackToStart_Click(object sender, EventArgs e)
        {
            var console = new OliveBranchBakes.AdminConsole();
            console.Show();
            CloseApplicationRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
