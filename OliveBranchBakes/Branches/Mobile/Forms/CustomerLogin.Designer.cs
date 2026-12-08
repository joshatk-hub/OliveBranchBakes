namespace OliveBranchBakes.Branches.Mobile.Forms
{
    partial class CustomerLogin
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
            label1 = new Label();
            txtUserName = new TextBox();
            txtPasswd = new TextBox();
            label2 = new Label();
            label3 = new Label();
            buttonOpenOrdering = new Button();
            buttonContinueGuest = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(535, 89);
            label1.TabIndex = 1;
            label1.Text = "Customer Login";
            // 
            // txtUserName
            // 
            txtUserName.Font = new Font("Segoe UI", 20F);
            txtUserName.Location = new Point(817, 330);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(503, 52);
            txtUserName.TabIndex = 2;
            // 
            // txtPasswd
            // 
            txtPasswd.Font = new Font("Segoe UI", 20F);
            txtPasswd.Location = new Point(817, 415);
            txtPasswd.Name = "txtPasswd";
            txtPasswd.Size = new Size(503, 52);
            txtPasswd.TabIndex = 3;
            txtPasswd.UseSystemPasswordChar = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(605, 333);
            label2.Name = "label2";
            label2.Size = new Size(189, 46);
            label2.TabIndex = 4;
            label2.Text = "Username:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(605, 418);
            label3.Name = "label3";
            label3.Size = new Size(180, 46);
            label3.TabIndex = 5;
            label3.Text = "Password:";
            // 
            // buttonOpenOrdering
            // 
            buttonOpenOrdering.Font = new Font("Segoe UI", 20F);
            buttonOpenOrdering.Location = new Point(605, 497);
            buttonOpenOrdering.Name = "buttonOpenOrdering";
            buttonOpenOrdering.Size = new Size(715, 128);
            buttonOpenOrdering.TabIndex = 6;
            buttonOpenOrdering.Text = "Continue";
            buttonOpenOrdering.UseVisualStyleBackColor = true;
            buttonOpenOrdering.Click += buttonOpenOrdering_Click;
            // 
            // buttonContinueGuest
            // 
            buttonContinueGuest.Font = new Font("Segoe UI", 20F);
            buttonContinueGuest.Location = new Point(605, 652);
            buttonContinueGuest.Name = "buttonContinueGuest";
            buttonContinueGuest.Size = new Size(715, 128);
            buttonContinueGuest.TabIndex = 7;
            buttonContinueGuest.Text = "Continue as Guest";
            buttonContinueGuest.UseVisualStyleBackColor = true;
            buttonContinueGuest.Click += buttonContinueGuest_Click;
            // 
            // CustomerLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 993);
            Controls.Add(buttonContinueGuest);
            Controls.Add(buttonOpenOrdering);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtPasswd);
            Controls.Add(txtUserName);
            Controls.Add(label1);
            Name = "CustomerLogin";
            Text = "CustomerLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUserName;
        private TextBox txtPasswd;
        private Label label2;
        private Label label3;
        private Button buttonOpenOrdering;
        private Button buttonContinueGuest;
    }
}