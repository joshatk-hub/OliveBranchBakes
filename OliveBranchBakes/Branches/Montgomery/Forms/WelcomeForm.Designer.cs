namespace OliveBranchBakes.Branches.Montgomery.Forms
{
    partial class WelcomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnStartOrder = new Button();
            btnAdminPortal = new Button();
            btnProjectInfo = new Button();
            btnCustomerAccount = new Button();
            btnBackToConsole = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(404, 54);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(107, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Olive Branch Bakes";
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(369, 110);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(180, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Fresh Cottage Breads and Sweets";
            lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnStartOrder
            // 
            btnStartOrder.FlatStyle = FlatStyle.Flat;
            btnStartOrder.Location = new Point(128, 242);
            btnStartOrder.Margin = new Padding(4, 3, 4, 3);
            btnStartOrder.Name = "btnStartOrder";
            btnStartOrder.Size = new Size(303, 81);
            btnStartOrder.TabIndex = 2;
            btnStartOrder.Text = "Start Guest Order";
            btnStartOrder.UseVisualStyleBackColor = true;
            btnStartOrder.Click += btnStartOrder_Click;
            // 
            // btnAdminPortal
            // 
            btnAdminPortal.FlatStyle = FlatStyle.Flat;
            btnAdminPortal.Location = new Point(70, 496);
            btnAdminPortal.Margin = new Padding(4, 3, 4, 3);
            btnAdminPortal.Name = "btnAdminPortal";
            btnAdminPortal.Size = new Size(210, 52);
            btnAdminPortal.TabIndex = 4;
            btnAdminPortal.Text = "Staff Portal";
            btnAdminPortal.UseVisualStyleBackColor = true;
            btnAdminPortal.Click += btnAdminPortal_Click;
            // 
            // btnProjectInfo
            // 
            btnProjectInfo.FlatStyle = FlatStyle.Flat;
            btnProjectInfo.Location = new Point(630, 496);
            btnProjectInfo.Margin = new Padding(4, 3, 4, 3);
            btnProjectInfo.Name = "btnProjectInfo";
            btnProjectInfo.Size = new Size(210, 52);
            btnProjectInfo.TabIndex = 5;
            btnProjectInfo.Text = "View Phase 1 Info";
            btnProjectInfo.UseVisualStyleBackColor = true;
            btnProjectInfo.Click += btnProjectInfo_Click;
            // 
            // btnCustomerAccount
            // 
            btnCustomerAccount.FlatStyle = FlatStyle.Flat;
            btnCustomerAccount.Location = new Point(502, 242);
            btnCustomerAccount.Margin = new Padding(4, 3, 4, 3);
            btnCustomerAccount.Name = "btnCustomerAccount";
            btnCustomerAccount.Size = new Size(303, 81);
            btnCustomerAccount.TabIndex = 6;
            btnCustomerAccount.Text = "Customer Sign In / Register";
            btnCustomerAccount.UseVisualStyleBackColor = true;
            btnCustomerAccount.Click += btnCustomerAccount_Click;
            // 
            // btnBackToConsole
            // 
            btnBackToConsole.Location = new Point(12, 555);
            btnBackToConsole.Name = "btnBackToConsole";
            btnBackToConsole.Size = new Size(120, 23);
            btnBackToConsole.TabIndex = 7;
            btnBackToConsole.Text = "Back To Console";
            btnBackToConsole.UseVisualStyleBackColor = true;
            btnBackToConsole.Click += btnBackToConsole_Click;
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(915, 590);
            Controls.Add(btnBackToConsole);
            Controls.Add(btnCustomerAccount);
            Controls.Add(btnProjectInfo);
            Controls.Add(btnAdminPortal);
            Controls.Add(btnStartOrder);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 3, 4, 3);
            Name = "WelcomeForm";
            Text = "WelcomeForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnStartOrder;
        private System.Windows.Forms.Button btnAdminPortal;
        private System.Windows.Forms.Button btnProjectInfo;
        private System.Windows.Forms.Button btnCustomerAccount;
        private Button btnBackToConsole;
    }
}