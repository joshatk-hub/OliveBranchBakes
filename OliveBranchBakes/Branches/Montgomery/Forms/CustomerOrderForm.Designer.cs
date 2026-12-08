namespace OliveBranchBakes.Branches.Montgomery.Forms
{
    partial class CustomerOrderForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlAllergyNotice = new System.Windows.Forms.Panel();
            this.lblAllergyWarning = new System.Windows.Forms.Label();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.lstMenu = new System.Windows.Forms.ListBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.lblTrayTitle = new System.Windows.Forms.Label();
            this.lstTray = new System.Windows.Forms.ListBox();
            this.lblAllergyNotes = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.chkAllergyConfirmed = new System.Windows.Forms.CheckBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnProceed = new System.Windows.Forms.Button();
            this.pnlAllergyNotice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(30, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(191, 13);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Olive Branch Bakes - Place Your Order";
            // 
            // pnlAllergyNotice
            // 
            this.pnlAllergyNotice.Controls.Add(this.lblAllergyWarning);
            this.pnlAllergyNotice.Location = new System.Drawing.Point(30, 60);
            this.pnlAllergyNotice.Name = "pnlAllergyNotice";
            this.pnlAllergyNotice.Size = new System.Drawing.Size(920, 45);
            this.pnlAllergyNotice.TabIndex = 1;
            // 
            // lblAllergyWarning
            // 
            this.lblAllergyWarning.AutoSize = true;
            this.lblAllergyWarning.Location = new System.Drawing.Point(15, 12);
            this.lblAllergyWarning.Name = "lblAllergyWarning";
            this.lblAllergyWarning.Size = new System.Drawing.Size(391, 13);
            this.lblAllergyWarning.TabIndex = 2;
            this.lblAllergyWarning.Text = "Safety Alert: Please record any nut or food allergies below so our baker is flagg" +
    "ed.";
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.AutoSize = true;
            this.lblMenuTitle.Location = new System.Drawing.Point(30, 125);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(83, 13);
            this.lblMenuTitle.TabIndex = 2;
            this.lblMenuTitle.Text = "Available Bakes";
            // 
            // lstMenu
            // 
            this.lstMenu.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstMenu.FormattingEnabled = true;
            this.lstMenu.ItemHeight = 20;
            this.lstMenu.Location = new System.Drawing.Point(30, 155);
            this.lstMenu.Name = "lstMenu";
            this.lstMenu.Size = new System.Drawing.Size(430, 284);
            this.lstMenu.TabIndex = 3;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(30, 470);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(26, 13);
            this.lblQuantity.TabIndex = 4;
            this.lblQuantity.Text = "Qty:";
            // 
            // numQuantity
            // 
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numQuantity.Location = new System.Drawing.Point(75, 466);
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(70, 29);
            this.numQuantity.TabIndex = 5;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Location = new System.Drawing.Point(160, 460);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(300, 46);
            this.btnAddToCart.TabIndex = 6;
            this.btnAddToCart.Text = "+ Add To Tray";
            this.btnAddToCart.UseVisualStyleBackColor = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // lblTrayTitle
            // 
            this.lblTrayTitle.AutoSize = true;
            this.lblTrayTitle.Location = new System.Drawing.Point(500, 125);
            this.lblTrayTitle.Name = "lblTrayTitle";
            this.lblTrayTitle.Size = new System.Drawing.Size(65, 13);
            this.lblTrayTitle.TabIndex = 7;
            this.lblTrayTitle.Text = "Current Tray";
            // 
            // lstTray
            // 
            this.lstTray.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstTray.FormattingEnabled = true;
            this.lstTray.ItemHeight = 20;
            this.lstTray.Location = new System.Drawing.Point(500, 155);
            this.lstTray.Name = "lstTray";
            this.lstTray.Size = new System.Drawing.Size(450, 184);
            this.lstTray.TabIndex = 8;
            // 
            // lblAllergyNotes
            // 
            this.lblAllergyNotes.AutoSize = true;
            this.lblAllergyNotes.Location = new System.Drawing.Point(500, 360);
            this.lblAllergyNotes.Name = "lblAllergyNotes";
            this.lblAllergyNotes.Size = new System.Drawing.Size(173, 13);
            this.lblAllergyNotes.TabIndex = 9;
            this.lblAllergyNotes.Text = "Allergy Notes / Dietary Instructions:";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(500, 385);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(450, 65);
            this.textBox1.TabIndex = 10;
            // 
            // chkAllergyConfirmed
            // 
            this.chkAllergyConfirmed.AutoSize = true;
            this.chkAllergyConfirmed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllergyConfirmed.Location = new System.Drawing.Point(500, 460);
            this.chkAllergyConfirmed.Name = "chkAllergyConfirmed";
            this.chkAllergyConfirmed.Size = new System.Drawing.Size(362, 21);
            this.chkAllergyConfirmed.TabIndex = 11;
            this.chkAllergyConfirmed.Text = "Flag this order for baker allergen review (nut allergy, etc.)";
            this.chkAllergyConfirmed.UseVisualStyleBackColor = true;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(500, 505);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(113, 13);
            this.lblSubtotal.TabIndex = 12;
            this.lblSubtotal.Text = "Estimated Total: $0.00";
            // 
            // btnBack
            // 
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(30, 585);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(170, 50);
            this.btnBack.TabIndex = 13;
            this.btnBack.Text = "Cancel / Return";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProceed.Location = new System.Drawing.Point(780, 585);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Size = new System.Drawing.Size(170, 50);
            this.btnProceed.TabIndex = 14;
            this.btnProceed.Text = "Review Order >";
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // CustomerOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.btnProceed);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.chkAllergyConfirmed);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblAllergyNotes);
            this.Controls.Add(this.lstTray);
            this.Controls.Add(this.lblTrayTitle);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lstMenu);
            this.Controls.Add(this.lblMenuTitle);
            this.Controls.Add(this.pnlAllergyNotice);
            this.Controls.Add(this.lblHeader);
            this.Name = "CustomerOrderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Olive Branch Bakes - Order Prototype";
            this.Load += new System.EventHandler(this.CustomerOrderForm_Load);
            this.pnlAllergyNotice.ResumeLayout(false);
            this.pnlAllergyNotice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlAllergyNotice;
        private System.Windows.Forms.Label lblAllergyWarning;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.ListBox lstMenu;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.Label lblTrayTitle;
        private System.Windows.Forms.ListBox lstTray;
        private System.Windows.Forms.Label lblAllergyNotes;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.CheckBox chkAllergyConfirmed;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnProceed;
    }
}