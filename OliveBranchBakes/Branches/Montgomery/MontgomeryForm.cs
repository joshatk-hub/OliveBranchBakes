using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OliveBranchBakes.Branches.Montgomery
{
    public partial class MontgomeryForm : Form
    {
        public MontgomeryForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Did this for easier updating later on rather than in having to go into label properties for everything.
            lblProjectName.Text = "Project: Olive Branch Bakes";
            lblStudentName.Text = "Developer: John A. Darden";
            lblPhase.Text = "Current Phase: Phase 1";
            lblClassInfo.Text = "Class: Object-Oriented Programming";
            lblDate.Text = "Date: September 29, 2026";
            lblDescription.Text = "Description: A desktop prototype to manage bakery orders and safety-critical allergy warnings.";
        }
    }
}
