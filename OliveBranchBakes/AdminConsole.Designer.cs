namespace OliveBranchBakes
{
    partial class AdminConsole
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
            btnMontgomery = new Button();
            btnHuntsville = new Button();
            label1 = new Label();
            label2 = new Label();
            btnMobile = new Button();
            SuspendLayout();
            // 
            // btnMontgomery
            // 
            btnMontgomery.Location = new Point(680, 495);
            btnMontgomery.Margin = new Padding(3, 4, 3, 4);
            btnMontgomery.Name = "btnMontgomery";
            btnMontgomery.Size = new Size(182, 31);
            btnMontgomery.TabIndex = 0;
            btnMontgomery.Text = "Montgomery Form";
            btnMontgomery.UseVisualStyleBackColor = true;
            btnMontgomery.Click += btnMontgomery_Click;
            // 
            // btnHuntsville
            // 
            btnHuntsville.Location = new Point(383, 495);
            btnHuntsville.Margin = new Padding(3, 4, 3, 4);
            btnHuntsville.Name = "btnHuntsville";
            btnHuntsville.Size = new Size(182, 31);
            btnHuntsville.TabIndex = 1;
            btnHuntsville.Text = "Huntsville Form";
            btnHuntsville.UseVisualStyleBackColor = true;
            btnHuntsville.Click += btnHuntsville_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(365, 12);
            label1.Name = "label1";
            label1.Size = new Size(223, 62);
            label1.TabIndex = 2;
            label1.Text = "Team J^3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(409, 79);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 3;
            label2.Text = "Theme: Alabama";
            // 
            // btnMobile
            // 
            btnMobile.Location = new Point(90, 495);
            btnMobile.Name = "btnMobile";
            btnMobile.Size = new Size(182, 31);
            btnMobile.TabIndex = 4;
            btnMobile.Text = "Mobile Form";
            btnMobile.UseVisualStyleBackColor = true;
            btnMobile.Click += btnMobile_Click;
            // 
            // AdminConsole
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(btnMobile);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHuntsville);
            Controls.Add(btnMontgomery);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminConsole";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMontgomery;
        private Button btnHuntsville;
        private Label label1;
        private Label label2;
        private Button btnMobile;
    }
}
