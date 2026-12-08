namespace OliveBranchBakes.Branches.Mobile.Forms
{
    partial class Welcome
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            buttonOpenCustomerLogin = new Button();
            label6 = new Label();
            buttonBackToConsole = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(1026, 89);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Olive Branch Bakes";
            // 
            // buttonOpenCustomerLogin
            // 
            buttonOpenCustomerLogin.Font = new Font("Segoe UI", 12F);
            buttonOpenCustomerLogin.Location = new Point(568, 347);
            buttonOpenCustomerLogin.Name = "buttonOpenCustomerLogin";
            buttonOpenCustomerLogin.Size = new Size(830, 310);
            buttonOpenCustomerLogin.TabIndex = 7;
            buttonOpenCustomerLogin.Text = "Get Started";
            buttonOpenCustomerLogin.UseVisualStyleBackColor = true;
            buttonOpenCustomerLogin.Click += buttonOpenCustomerLogin_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label6.Location = new Point(1550, 9);
            label6.Name = "label6";
            label6.Size = new Size(340, 89);
            label6.TabIndex = 5;
            label6.Text = "DateTime";
            label6.TextAlign = ContentAlignment.TopRight;
            // 
            // buttonBackToConsole
            // 
            buttonBackToConsole.Location = new Point(29, 841);
            buttonBackToConsole.Name = "buttonBackToConsole";
            buttonBackToConsole.Size = new Size(438, 117);
            buttonBackToConsole.TabIndex = 8;
            buttonBackToConsole.Text = "Back to Admin Console";
            buttonBackToConsole.UseVisualStyleBackColor = true;
            buttonBackToConsole.Click += buttonBackToConsole_Click;
            // 
            // Welcome
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1902, 993);
            Controls.Add(buttonBackToConsole);
            Controls.Add(buttonOpenCustomerLogin);
            Controls.Add(label6);
            Controls.Add(label1);
            Name = "Welcome";
            Text = "Olive Branch Bakes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonOpenCustomerLogin;
        private Label label6;
        private Button buttonBackToConsole;
    }
}
