using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakes.Branches.Montgomery.Forms
{
    public static class BakeryTheme
    {
        //colors from google doc as well as an alert color
        public static Color Maroon = Color.FromArgb(146, 49, 49);
        public static Color LighterRed = Color.FromArgb(205, 77, 76);
        public static Color Grayish = Color.FromArgb(227, 221, 208);
        public static Color DangerAlert = Color.FromArgb(178, 34, 34);

        //Changes fonts for headers and buttons and stuff to Yu Gothic
        public static Font HeaderFont = new Font("Yu Gothic", 18F, FontStyle.Bold);
        public static Font SubHeaderFont = new Font("Yu Gothic", 12F, FontStyle.Bold);
        public static Font BodyFont = new Font("Yu Gothic", 11F, FontStyle.Regular);
        public static Font ButtonFont = new Font("Yu Gothic", 11F, FontStyle.Bold);
        public static Font AllergyFont = new Font("Yu Gothic", 11F, FontStyle.Bold | FontStyle.Underline);

        public static void ApplyTheme(Form form)
        {
            if (form.Name == "AdminConsole")
            {
                form.Text = "Olive Branch Bakes - Admin Console";
            }
            else if (form.Name == "frmLogin")
            {
                form.Text = "Olive Branch Bakes - Admin Login";
            }
            else
            {
                form.Text = "Olive Branch Bakes - Montgomery";
                using (var ms = new MemoryStream(OliveBranchBakes.Branches.Montgomery.Properties.Resources.montgomeryicon))
                {
                    form.Icon = new Icon(ms);
                }
            }

            form.BackColor = Maroon;
            form.ForeColor = Color.White;
            form.Font = BodyFont;

            StyleControls(form.Controls, form);
        }

        private static void StyleControls(Control.ControlCollection controls, Form form)
        {
            foreach (Control ctrl in controls)
            {
                string name = ctrl.Name.ToLower();
                string text = ctrl.Text.ToLower();

                if (ctrl is Button btn)
                {
                    btn.BackColor = Grayish;
                    btn.ForeColor = LighterRed;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = LighterRed;
                    btn.FlatAppearance.BorderSize = 2;

                    //back to console button stability
                    if (btn.Height < 34)
                    {
                        btn.Height = 34;
                        btn.Font = new Font("Yu Gothic", 9.5F, FontStyle.Bold);
                    }
                    else
                    {
                        btn.Font = ButtonFont;
                    }
                }
                else if (ctrl is Label || ctrl is CheckBox || ctrl is RadioButton || ctrl is GroupBox)
                {
                    //mian page headers
                    if (name.Contains("title") && !name.Contains("sub") && !name.Contains("menu") && !name.Contains("tray") || name.Contains("header"))
                    {
                        ctrl.Font = HeaderFont;
                        ctrl.ForeColor = Color.White;

                        //recenter
                        if (form.Name == "WelcomeForm")
                            ctrl.Left = (form.ClientSize.Width - ctrl.Width) / 2;
                    }
                    //error in main menu admin login
                    else if (name.Contains("error"))
                    {
                        ctrl.Font = new Font("Yu Gothic", 10.5F, FontStyle.Bold);
                        ctrl.ForeColor = Grayish;
                    }
                    //allergy labels and check boxes
                    else if (name.Contains("allergy") || name.Contains("allergies") || text.Contains("allergy") || text.Contains("allergies"))
                    {
                        ctrl.Font = AllergyFont;

                        if (ctrl.Parent != null && ctrl.Parent.BackColor == Grayish)
                            ctrl.ForeColor = DangerAlert;
                        else
                            ctrl.ForeColor = Color.White;
                    }
                    //subheaders and totals
                    else if (name.Contains("subtitle") || name.Contains("heading") || name.Contains("menutitle") || name.Contains("traytitle") || name.Contains("total") || name.Contains("queue"))
                    {
                        ctrl.Font = SubHeaderFont;
                        ctrl.ForeColor = Color.White;

                        if (form.Name == "WelcomeForm" && name.Contains("subtitle"))
                            ctrl.Left = (form.ClientSize.Width - ctrl.Width) / 2;
                    }
                    //regular labels
                    else
                    {
                        ctrl.Font = BodyFont;
                        ctrl.ForeColor = Color.White;
                    }
                }
                else if (ctrl is TextBox || ctrl is ListBox || ctrl is NumericUpDown)
                {
                    ctrl.Font = BodyFont;
                    ctrl.BackColor = Grayish;
                    ctrl.ForeColor = Maroon;
                }
                else if (ctrl is Panel || ctrl is FlowLayoutPanel || ctrl is TableLayoutPanel)
                {
                    if (name.Contains("allergy") || ctrl.BackColor == Grayish)
                        ctrl.BackColor = Grayish;
                    else
                        ctrl.BackColor = Maroon;
                }

                if (ctrl.HasChildren)
                {
                    StyleControls(ctrl.Controls, form);
                }
            }
        }
    }
}
