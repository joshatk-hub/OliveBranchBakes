namespace OliveBranchBakes.Branches.Mobile.Forms
{
    partial class OrderSummary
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
            buttonBackToStart = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(541, 89);
            label1.TabIndex = 2;
            label1.Text = "Order Summary";
            // 
            // buttonBackToStart
            // 
            buttonBackToStart.Font = new Font("Segoe UI", 12F);
            buttonBackToStart.Location = new Point(536, 341);
            buttonBackToStart.Name = "buttonBackToStart";
            buttonBackToStart.Size = new Size(830, 310);
            buttonBackToStart.TabIndex = 8;
            buttonBackToStart.Text = "Back to Admin Console";
            buttonBackToStart.UseVisualStyleBackColor = true;
            buttonBackToStart.Click += buttonBackToStart_Click;
            // 
            // OrderSummary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 993);
            Controls.Add(buttonBackToStart);
            Controls.Add(label1);
            Name = "OrderSummary";
            Text = "OrderSummary";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonBackToStart;
    }
}