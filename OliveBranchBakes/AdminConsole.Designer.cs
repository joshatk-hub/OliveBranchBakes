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
            SuspendLayout();
            // 
            // btnMontgomery
            // 
            btnMontgomery.Location = new Point(595, 371);
            btnMontgomery.Name = "btnMontgomery";
            btnMontgomery.Size = new Size(159, 23);
            btnMontgomery.TabIndex = 0;
            btnMontgomery.Text = "Montgomery Form";
            btnMontgomery.UseVisualStyleBackColor = true;
            btnMontgomery.Click += btnMontgomery_Click;
            // 
            // AdminConsole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMontgomery);
            Name = "AdminConsole";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnMontgomery;
    }
}
