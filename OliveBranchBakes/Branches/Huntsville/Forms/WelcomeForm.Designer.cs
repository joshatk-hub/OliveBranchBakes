namespace OliveBranchBakes.Branches.Huntsville.Forms
{
    partial class WelcomeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WelcomeForm));
            btnPlaceOrder = new Button();
            btnAdminPortal = new Button();
            button1 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.BackColor = Color.Firebrick;
            btnPlaceOrder.FlatStyle = FlatStyle.Flat;
            btnPlaceOrder.ForeColor = Color.White;
            btnPlaceOrder.Location = new Point(59, 35);
            btnPlaceOrder.Margin = new Padding(2);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(105, 90);
            btnPlaceOrder.TabIndex = 0;
            btnPlaceOrder.Text = "Place an Order";
            btnPlaceOrder.UseVisualStyleBackColor = false;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnAdminPortal
            // 
            btnAdminPortal.BackColor = Color.Firebrick;
            btnAdminPortal.FlatStyle = FlatStyle.Flat;
            btnAdminPortal.ForeColor = Color.White;
            btnAdminPortal.Location = new Point(239, 35);
            btnAdminPortal.Margin = new Padding(2);
            btnAdminPortal.Name = "btnAdminPortal";
            btnAdminPortal.Size = new Size(105, 90);
            btnAdminPortal.TabIndex = 1;
            btnAdminPortal.Text = "Administrator Portal";
            btnAdminPortal.UseVisualStyleBackColor = false;
            btnAdminPortal.Click += btnAdminPortal_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Firebrick;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(151, 129);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(105, 29);
            button1.TabIndex = 2;
            button1.Text = "Back to Console";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(96, 9);
            label1.Name = "label1";
            label1.Size = new Size(215, 15);
            label1.TabIndex = 3;
            label1.Text = "Olive Branch Bakes: Huntsville Location";
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(205, 77, 76);
            ClientSize = new Size(405, 176);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(btnAdminPortal);
            Controls.Add(btnPlaceOrder);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2);
            Name = "WelcomeForm";
            Text = "Welcome";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPlaceOrder;
        private Button btnAdminPortal;
        private Button button1;
        private Label label1;
    }
}
