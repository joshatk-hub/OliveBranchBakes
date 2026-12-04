using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class AppTheme
    {
        public static readonly Color Cream =
        ColorTranslator.FromHtml("#F5EBD8");

        public static readonly Color Olive =
            ColorTranslator.FromHtml("#606B3A");

        public static readonly Color WarmBrown =
            ColorTranslator.FromHtml("#604735");

        public static readonly Color HoneyGold =
            ColorTranslator.FromHtml("#D6A84F");

        public static Color SeasonalAccent
        {
            get
            {
                int month = DateTime.Now.Month;

                return month switch
                {
                    3 or 4 or 5 =>
                        ColorTranslator.FromHtml("#A7B98A"), // Spring

                    6 or 7 or 8 =>
                        ColorTranslator.FromHtml("#D98C5F"), // Summer

                    9 or 10 or 11 =>
                        ColorTranslator.FromHtml("#C47A45"), // Fall

                    _ =>
                        ColorTranslator.FromHtml("#7A9EAD")  // Winter
                };
            }
        }
        public static void Apply(Form form)
        {
            form.BackColor = Cream;
            form.ForeColor = Olive;
            foreach (Control control in form.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = Olive;
                    button.ForeColor = Cream;
                    button.UseVisualStyleBackColor = false;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 10;
                    button.FlatAppearance.BorderColor = HoneyGold;
                    button.FlatAppearance.MouseOverBackColor =
                        SeasonalAccent;
                    button.FlatAppearance.MouseDownBackColor =
                        WarmBrown;
                    button.Font = new Font(
                        "Segoe UI Semibold", 18F, FontStyle.Bold);
                }
                else if (control is Label label)
                {
                    label.ForeColor = Olive;
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = Cream;
                    textBox.ForeColor = Olive;
                }
            }
        }
    }
}
