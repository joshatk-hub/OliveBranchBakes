using System;
using System.Collections.Generic;
using System.Text;

namespace OliveBranchBakes.Branches.Mobile.Models
{
    public class AppTheme
    {
        public static readonly Color BackgroundColor = ColorTranslator.FromHtml("#F5EBD8"); // Cream

        public static readonly Color TextColor = ColorTranslator.FromHtml("#923131"); // Maroon

        public static readonly Color Accent1 = ColorTranslator.FromHtml("#E3DDD0"); // Grayish

        public static readonly Color Accent2 = ColorTranslator.FromHtml("#CD4D4C"); // Lighter Red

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
            form.BackColor = BackgroundColor;
            form.ForeColor = TextColor;
            foreach (Control control in form.Controls)
            {
                if (control is Button button)
                {
                    button.BackColor = TextColor;
                    button.ForeColor = BackgroundColor;
                    button.UseVisualStyleBackColor = false;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 10;
                    button.FlatAppearance.BorderColor = Accent2;
                    button.FlatAppearance.MouseOverBackColor =
                        SeasonalAccent;
                    button.FlatAppearance.MouseDownBackColor =
                        Accent1;
                    button.Font = new Font(
                        "Yu Gothic", 18F, FontStyle.Bold);
                }
                else if (control is Label label)
                {
                    label.ForeColor = TextColor;
                    label.Font = new Font(
                        "Yu Gothic", label.Font.Size, label.Font.Style);
                }
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = BackgroundColor;
                    textBox.ForeColor = TextColor;
                    textBox.Font = new Font(
                        "Yu Gothic", textBox.Font.Size, textBox.Font.Style);
                }
            }
        }
    }
}
