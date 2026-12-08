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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminConsole));
            btnMontgomery = new Button();
            btnHuntsville = new Button();
            label1 = new Label();
            label2 = new Label();
            btnMobile = new Button();
            btnLogOut = new Button();
            SuspendLayout();
            // 
            // btnMontgomery
            // 
            btnMontgomery.Location = new Point(595, 296);
            btnMontgomery.Name = "btnMontgomery";
            btnMontgomery.Size = new Size(159, 23);
            btnMontgomery.TabIndex = 0;
            btnMontgomery.Text = "Montgomery Form";
            btnMontgomery.UseVisualStyleBackColor = true;
            btnMontgomery.Click += btnMontgomery_Click;
            // 
            // btnHuntsville
            // 
            btnHuntsville.Location = new Point(335, 296);
            btnHuntsville.Name = "btnHuntsville";
            btnHuntsville.Size = new Size(159, 23);
            btnHuntsville.TabIndex = 1;
            btnHuntsville.Text = "Huntsville Form";
            btnHuntsville.UseVisualStyleBackColor = true;
            btnHuntsville.Click += btnHuntsville_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(319, 9);
            label1.Name = "label1";
            label1.Size = new Size(175, 50);
            label1.TabIndex = 2;
            label1.Text = "Team J^3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(358, 59);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 3;
            label2.Text = "Theme: Alabama";
            // 
            // btnMobile
            // 
            btnMobile.Location = new Point(79, 296);
            btnMobile.Margin = new Padding(3, 2, 3, 2);
            btnMobile.Name = "btnMobile";
            btnMobile.Size = new Size(159, 23);
            btnMobile.TabIndex = 4;
            btnMobile.Text = "Mobile Form";
            btnMobile.UseVisualStyleBackColor = true;
            btnMobile.Click += btnMobile_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(646, 415);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(108, 23);
            btnLogOut.TabIndex = 5;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // AdminConsole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogOut);
            Controls.Add(btnMobile);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHuntsville);
            Controls.Add(btnMontgomery);
            Icon = (Icon)resources.GetObject("$this.Icon");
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
        private Button btnLogOut;
    }
}
