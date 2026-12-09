namespace OliveBranchBakes.Branches.Mobile.Forms
{
    partial class CustomerOrdering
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
            buttonOrder = new Button();
            buttonCancel = new Button();
            listViewProducts = new ListView();
            labelGreeting = new Label();
            label2 = new Label();
            labelCartImg = new Label();
            labelCartCount = new Label();
            comboCategory = new ComboBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // buttonOrder
            // 
            buttonOrder.Location = new Point(960, 788);
            buttonOrder.Name = "buttonOrder";
            buttonOrder.Size = new Size(930, 193);
            buttonOrder.TabIndex = 0;
            buttonOrder.Text = "Continue";
            buttonOrder.UseVisualStyleBackColor = true;
            buttonOrder.Click += buttonOrder_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(12, 788);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(930, 193);
            buttonCancel.TabIndex = 1;
            buttonCancel.Text = "Log Out";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // listViewProducts
            // 
            listViewProducts.CheckBoxes = true;
            listViewProducts.Font = new Font("Segoe UI", 20F);
            listViewProducts.FullRowSelect = true;
            listViewProducts.GridLines = true;
            listViewProducts.Location = new Point(12, 207);
            listViewProducts.Name = "listViewProducts";
            listViewProducts.Size = new Size(1878, 557);
            listViewProducts.TabIndex = 2;
            listViewProducts.UseCompatibleStateImageBehavior = false;
            listViewProducts.View = View.Details;
            listViewProducts.ItemChecked += listViewProducts_ItemChecked;
            // 
            // labelGreeting
            // 
            labelGreeting.AutoSize = true;
            labelGreeting.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            labelGreeting.Location = new Point(12, 9);
            labelGreeting.Name = "labelGreeting";
            labelGreeting.Size = new Size(497, 89);
            labelGreeting.TabIndex = 3;
            labelGreeting.Text = "Place an Order";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(25, 121);
            label2.Name = "label2";
            label2.Size = new Size(413, 46);
            label2.TabIndex = 4;
            label2.Text = "What sounds good today?";
            // 
            // labelCartImg
            // 
            labelCartImg.Image = Properties.Resources.cart;
            labelCartImg.Location = new Point(1314, 41);
            labelCartImg.Name = "labelCartImg";
            labelCartImg.Size = new Size(151, 133);
            labelCartImg.TabIndex = 5;
            // 
            // labelCartCount
            // 
            labelCartCount.AutoSize = true;
            labelCartCount.Font = new Font("Segoe UI", 40F, FontStyle.Bold);
            labelCartCount.Location = new Point(1507, 67);
            labelCartCount.Name = "labelCartCount";
            labelCartCount.Size = new Size(212, 89);
            labelCartCount.TabIndex = 6;
            labelCartCount.Text = "$0.00";
            // 
            // comboCategory
            // 
            comboCategory.Font = new Font("Segoe UI", 20F);
            comboCategory.FormattingEnabled = true;
            comboCategory.Location = new Point(857, 121);
            comboCategory.Name = "comboCategory";
            comboCategory.Size = new Size(316, 53);
            comboCategory.TabIndex = 7;
            comboCategory.SelectedIndexChanged += comboCategory_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(688, 121);
            label3.Name = "label3";
            label3.Size = new Size(163, 46);
            label3.TabIndex = 8;
            label3.Text = "Category:";
            // 
            // CustomerOrdering
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 993);
            Controls.Add(label3);
            Controls.Add(comboCategory);
            Controls.Add(labelCartCount);
            Controls.Add(labelCartImg);
            Controls.Add(label2);
            Controls.Add(labelGreeting);
            Controls.Add(listViewProducts);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOrder);
            Name = "CustomerOrdering";
            Text = "Customer Ordering";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOrder;
        private Button buttonCancel;
        private ListView listViewProducts;
        private Label labelGreeting;
        private Label label2;
        private Label labelCartImg;
        private Label labelCartCount;
        private ComboBox comboCategory;
        private Label label3;
    }
}