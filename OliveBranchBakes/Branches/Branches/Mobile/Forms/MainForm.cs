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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowForm(new Welcome());
        }
        public void ShowForm(Form form)
        {
            // Remove previous form
            foreach (Control control in panelMain.Controls)
            {
                control.Dispose();
            }

            panelMain.Controls.Clear();

            // Subscribe to navigation requests
            if (form is INavigable navForm)
            {
                navForm.NavigationRequested += (s, destination) =>
                {
                    string fullName = $"OliveBranchBakes.Branches.Mobile.Forms.{destination}";

                    Type formType = Type.GetType(fullName);

                    if (formType == null || !typeof(Form).IsAssignableFrom(formType))
                    {
                        MessageBox.Show($"Form '{destination}' was not found.");
                        return;
                    }

                    Form form = (Form)Activator.CreateInstance(formType);

                    ShowForm(form);
                };
                navForm.CloseApplicationRequested += (s, e) =>
                {
                    this.Close();
                };
            }

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelMain.Controls.Add(form);
            form.Show();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataStore.SaveProducts(MenuService.menuListMaster);
        }
    }
}
