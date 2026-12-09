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
            listViewSummary = new ListView();
            label2 = new Label();
            labelSubtotal = new Label();
            label3 = new Label();
            buttonPlaceOrder = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            txtDate = new TextBox();
            label5 = new Label();
            txtTime = new TextBox();
            label4 = new Label();
            label6 = new Label();
            labelDiscount = new Label();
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
            buttonBackToStart.Location = new Point(12, 788);
            buttonBackToStart.Name = "buttonBackToStart";
            buttonBackToStart.Size = new Size(930, 193);
            buttonBackToStart.TabIndex = 8;
            buttonBackToStart.Text = "Back to Admin Console";
            buttonBackToStart.UseVisualStyleBackColor = true;
            buttonBackToStart.Click += buttonBackToStart_Click;
            // 
            // listViewSummary
            // 
            listViewSummary.Font = new Font("Segoe UI", 20F);
            listViewSummary.FullRowSelect = true;
            listViewSummary.GridLines = true;
            listViewSummary.Location = new Point(12, 218);
            listViewSummary.Name = "listViewSummary";
            listViewSummary.Size = new Size(1878, 322);
            listViewSummary.TabIndex = 9;
            listViewSummary.UseCompatibleStateImageBehavior = false;
            listViewSummary.View = View.Details;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(25, 120);
            label2.Name = "label2";
            label2.Size = new Size(249, 46);
            label2.TabIndex = 10;
            label2.Text = "Will that be all?";
            // 
            // labelSubtotal
            // 
            labelSubtotal.AutoSize = true;
            labelSubtotal.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            labelSubtotal.Location = new Point(343, 623);
            labelSubtotal.Name = "labelSubtotal";
            labelSubtotal.Size = new Size(212, 89);
            labelSubtotal.TabIndex = 11;
            labelSubtotal.Text = "$0.00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label3.Location = new Point(12, 623);
            label3.Name = "label3";
            label3.Size = new Size(325, 89);
            label3.TabIndex = 12;
            label3.Text = "Subtotal:";
            // 
            // buttonPlaceOrder
            // 
            buttonPlaceOrder.Font = new Font("Segoe UI", 12F);
            buttonPlaceOrder.Location = new Point(960, 788);
            buttonPlaceOrder.Name = "buttonPlaceOrder";
            buttonPlaceOrder.Size = new Size(930, 193);
            buttonPlaceOrder.TabIndex = 13;
            buttonPlaceOrder.Text = "Place Order";
            buttonPlaceOrder.UseVisualStyleBackColor = true;
            buttonPlaceOrder.Click += buttonPlaceOrder_Click;
            // 
            // txtDate
            // 
            txtDate.Font = new Font("Segoe UI", 20F);
            txtDate.Location = new Point(1610, 604);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(237, 52);
            txtDate.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(1193, 607);
            label5.Name = "label5";
            label5.Size = new Size(344, 46);
            label5.TabIndex = 17;
            label5.Text = "Date (mm/dd/yyyy):";
            // 
            // txtTime
            // 
            txtTime.Font = new Font("Segoe UI", 20F);
            txtTime.Location = new Point(1610, 684);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(237, 52);
            txtTime.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            label4.Location = new Point(928, 593);
            label4.Name = "label4";
            label4.Size = new Size(250, 89);
            label4.TabIndex = 18;
            label4.Text = "Pickup";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(1193, 687);
            label6.Name = "label6";
            label6.Size = new Size(389, 46);
            label6.TabIndex = 19;
            label6.Text = "Time (hh:mm AM/PM):";
            // 
            // labelDiscount
            // 
            labelDiscount.AutoSize = true;
            labelDiscount.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDiscount.Location = new Point(25, 722);
            labelDiscount.Name = "labelDiscount";
            labelDiscount.Size = new Size(162, 46);
            labelDiscount.TabIndex = 20;
            labelDiscount.Text = "Discount";
            // 
            // OrderSummary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 993);
            Controls.Add(labelDiscount);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(txtTime);
            Controls.Add(txtDate);
            Controls.Add(buttonPlaceOrder);
            Controls.Add(label3);
            Controls.Add(labelSubtotal);
            Controls.Add(label2);
            Controls.Add(listViewSummary);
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
        private ListView listViewSummary;
        private Label label2;
        private Label labelSubtotal;
        private Label label3;
        private Button buttonPlaceOrder;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox txtDate;
        private Label label5;
        private TextBox txtTime;
        private Label label4;
        private Label label6;
        private Label labelDiscount;
    }
}