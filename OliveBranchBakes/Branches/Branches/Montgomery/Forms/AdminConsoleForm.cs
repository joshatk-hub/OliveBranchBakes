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
    public partial class AdminConsoleForm : Form
    {
        public AdminConsoleForm()
        {
            InitializeComponent();
            ApplyTheme();
            LoadQueue();
        }

        private void ApplyTheme()
        {
            this.BackColor = BakeryTheme.Cream;

            lblTitle.Font = BakeryTheme.HeaderFont;
            lblTitle.ForeColor = BakeryTheme.WarmBrown;

            lblSubtitle.Font = BakeryTheme.BodyFont;
            lblSubtitle.ForeColor = BakeryTheme.WarmBrown;

            lblQueue.Font = BakeryTheme.SubHeaderFont;
            lblQueue.ForeColor = BakeryTheme.WarmBrown;

            btnMarkReady.BackColor = BakeryTheme.OliveGreen;
            btnMarkReady.ForeColor = Color.White;
            btnMarkReady.Font = BakeryTheme.ButtonFont;

            btnAllergyFilter.BackColor = BakeryTheme.DangerAlert;
            btnAllergyFilter.ForeColor = Color.White;
            btnAllergyFilter.Font = BakeryTheme.ButtonFont;

            btnResetQueue.BackColor = BakeryTheme.HoneyGold;
            btnResetQueue.ForeColor = BakeryTheme.WarmBrown;
            btnResetQueue.Font = BakeryTheme.ButtonFont;

            btnLogout.BackColor = BakeryTheme.WarmBrown;
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = BakeryTheme.ButtonFont;
        }

        private void LoadQueue()
        {
            lstActiveOrders.Items.Clear();
            lstActiveOrders.Items.Add("[Order #101] Mark S. — 2x Sourdough Boule — Status: In Preparation [NO ALLERGIES]");
            lstActiveOrders.Items.Add("[Order #102] Brenda T. — 1x Pecan Sticky Buns — Status: Pending [*** PEANUT/TREE NUT ALLERGY ALERT ***]");
            lstActiveOrders.Items.Add("[Order #103] Church Fellowship — 4x Focaccia — Status: In Preparation [NO ALLERGIES]");
            lstActiveOrders.Items.Add("[Order #104] Rachel G. — 2x Cinnamon Rolls — Status: Pending [*** SEVERE NUT ALLERGY ***]");
        }

        private void btnMarkReady_Click(object sender, EventArgs e)
        {
            if (lstActiveOrders.SelectedItem == null)
            {
                MessageBox.Show("Please select an order from the list.", "Selection Needed");
                return;
            }

            string selected = lstActiveOrders.SelectedItem.ToString();
            int index = lstActiveOrders.SelectedIndex;
            lstActiveOrders.Items[index] = selected.Replace("In Preparation", "Ready for Pickup").Replace("Pending", "Ready for Pickup");
            MessageBox.Show("Order marked as Ready for Pickup.", "Status Updated");
        }

        private void btnAllergyFilter_Click(object sender, EventArgs e)
        {
            lstActiveOrders.Items.Clear();
            lstActiveOrders.Items.Add("[Order #102] Brenda T. — 1x Pecan Sticky Buns — Status: Pending [*** PEANUT/TREE NUT ALLERGY ALERT ***]");
            lstActiveOrders.Items.Add("[Order #104] Rachel G. — 2x Cinnamon Rolls — Status: Pending [*** SEVERE NUT ALLERGY ***]");
        }

        private void btnResetQueue_Click(object sender, EventArgs e)
        {
            LoadQueue();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
