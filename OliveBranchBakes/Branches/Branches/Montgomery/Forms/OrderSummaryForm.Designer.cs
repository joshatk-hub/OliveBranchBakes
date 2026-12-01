namespace OliveBranchBakes.Branches.Montgomery.Forms
{
    partial class OrderSummaryForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblItemsHeading = new System.Windows.Forms.Label();
            this.lstOrderReview = new System.Windows.Forms.ListBox();
            this.pnlAllergyAlert = new System.Windows.Forms.Panel();
            this.lblAllergyAlertText = new System.Windows.Forms.Label();
            this.lblPickupNotice = new System.Windows.Forms.Label();
            this.lblFinalTotal = new System.Windows.Forms.Label();
            this.btnBackToEdit = new System.Windows.Forms.Button();
            this.btnConfirmOrder = new System.Windows.Forms.Button();
            this.pnlAllergyAlert.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(156, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Review and Confirm Your Order";
            // 
            // lblItemsHeading
            // 
            this.lblItemsHeading.AutoSize = true;
            this.lblItemsHeading.Location = new System.Drawing.Point(30, 75);
            this.lblItemsHeading.Name = "lblItemsHeading";
            this.lblItemsHeading.Size = new System.Drawing.Size(64, 13);
            this.lblItemsHeading.TabIndex = 1;
            this.lblItemsHeading.Text = "Order Items:";
            // 
            // lstOrderReview
            // 
            this.lstOrderReview.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstOrderReview.FormattingEnabled = true;
            this.lstOrderReview.ItemHeight = 20;
            this.lstOrderReview.Location = new System.Drawing.Point(30, 100);
            this.lstOrderReview.Name = "lstOrderReview";
            this.lstOrderReview.Size = new System.Drawing.Size(670, 164);
            this.lstOrderReview.TabIndex = 2;
            // 
            // pnlAllergyAlert
            // 
            this.pnlAllergyAlert.Controls.Add(this.lblAllergyAlertText);
            this.pnlAllergyAlert.Location = new System.Drawing.Point(30, 295);
            this.pnlAllergyAlert.Name = "pnlAllergyAlert";
            this.pnlAllergyAlert.Size = new System.Drawing.Size(670, 55);
            this.pnlAllergyAlert.TabIndex = 3;
            // 
            // lblAllergyAlertText
            // 
            this.lblAllergyAlertText.AutoSize = true;
            this.lblAllergyAlertText.Location = new System.Drawing.Point(15, 16);
            this.lblAllergyAlertText.Name = "lblAllergyAlertText";
            this.lblAllergyAlertText.Size = new System.Drawing.Size(284, 13);
            this.lblAllergyAlertText.TabIndex = 0;
            this.lblAllergyAlertText.Text = "Safety Warning: Nut Allergy Alert Flagged for Baker Intake.";
            // 
            // lblPickupNotice
            // 
            this.lblPickupNotice.AutoSize = true;
            this.lblPickupNotice.Location = new System.Drawing.Point(30, 370);
            this.lblPickupNotice.Name = "lblPickupNotice";
            this.lblPickupNotice.Size = new System.Drawing.Size(318, 13);
            this.lblPickupNotice.TabIndex = 4;
            this.lblPickupNotice.Text = "Requested Pickup: Tomorrow at 10:00 AM (Olive Branch Kitchen)";
            // 
            // lblFinalTotal
            // 
            this.lblFinalTotal.AutoSize = true;
            this.lblFinalTotal.Location = new System.Drawing.Point(30, 405);
            this.lblFinalTotal.Name = "lblFinalTotal";
            this.lblFinalTotal.Size = new System.Drawing.Size(141, 13);
            this.lblFinalTotal.TabIndex = 5;
            this.lblFinalTotal.Text = "Total Due at Pickup: $17.50";
            // 
            // btnBackToEdit
            // 
            this.btnBackToEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToEdit.Location = new System.Drawing.Point(30, 460);
            this.btnBackToEdit.Name = "btnBackToEdit";
            this.btnBackToEdit.Size = new System.Drawing.Size(180, 50);
            this.btnBackToEdit.TabIndex = 6;
            this.btnBackToEdit.Text = "< Back to Edit";
            this.btnBackToEdit.UseVisualStyleBackColor = true;
            this.btnBackToEdit.Click += new System.EventHandler(this.btnBackToEdit_Click);
            // 
            // btnConfirmOrder
            // 
            this.btnConfirmOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmOrder.Location = new System.Drawing.Point(470, 460);
            this.btnConfirmOrder.Name = "btnConfirmOrder";
            this.btnConfirmOrder.Size = new System.Drawing.Size(230, 50);
            this.btnConfirmOrder.TabIndex = 7;
            this.btnConfirmOrder.Text = "Confirm And Submit Order";
            this.btnConfirmOrder.UseVisualStyleBackColor = true;
            this.btnConfirmOrder.Click += new System.EventHandler(this.btnConfirmOrder_Click);
            // 
            // OrderSummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 541);
            this.Controls.Add(this.btnConfirmOrder);
            this.Controls.Add(this.btnBackToEdit);
            this.Controls.Add(this.lblFinalTotal);
            this.Controls.Add(this.lblPickupNotice);
            this.Controls.Add(this.pnlAllergyAlert);
            this.Controls.Add(this.lstOrderReview);
            this.Controls.Add(this.lblItemsHeading);
            this.Controls.Add(this.lblTitle);
            this.Name = "OrderSummaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Order Summary";
            this.pnlAllergyAlert.ResumeLayout(false);
            this.pnlAllergyAlert.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblItemsHeading;
        private System.Windows.Forms.ListBox lstOrderReview;
        private System.Windows.Forms.Panel pnlAllergyAlert;
        private System.Windows.Forms.Label lblAllergyAlertText;
        private System.Windows.Forms.Label lblPickupNotice;
        private System.Windows.Forms.Label lblFinalTotal;
        private System.Windows.Forms.Button btnBackToEdit;
        private System.Windows.Forms.Button btnConfirmOrder;
    }
}