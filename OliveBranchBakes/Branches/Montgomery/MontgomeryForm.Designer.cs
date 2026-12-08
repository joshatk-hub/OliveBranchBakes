namespace OliveBranchBakes.Branches.Montgomery
{
    partial class MontgomeryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MontgomeryForm));
            lblProjectName = new Label();
            lblStudentName = new Label();
            lblPhase = new Label();
            lblClassInfo = new Label();
            lblDate = new Label();
            lblDescription = new Label();
            SuspendLayout();
            // 
            // lblProjectName
            // 
            lblProjectName.AutoSize = true;
            lblProjectName.Location = new Point(14, 10);
            lblProjectName.Margin = new Padding(4, 0, 4, 0);
            lblProjectName.Name = "lblProjectName";
            lblProjectName.Size = new Size(47, 15);
            lblProjectName.TabIndex = 0;
            lblProjectName.Text = "Project:";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(14, 39);
            lblStudentName.Margin = new Padding(4, 0, 4, 0);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(63, 15);
            lblStudentName.TabIndex = 1;
            lblStudentName.Text = "Developer:";
            // 
            // lblPhase
            // 
            lblPhase.AutoSize = true;
            lblPhase.Location = new Point(14, 70);
            lblPhase.Margin = new Padding(4, 0, 4, 0);
            lblPhase.Name = "lblPhase";
            lblPhase.Size = new Size(84, 15);
            lblPhase.TabIndex = 2;
            lblPhase.Text = "Current Phase:";
            // 
            // lblClassInfo
            // 
            lblClassInfo.AutoSize = true;
            lblClassInfo.Location = new Point(14, 100);
            lblClassInfo.Margin = new Padding(4, 0, 4, 0);
            lblClassInfo.Name = "lblClassInfo";
            lblClassInfo.Size = new Size(37, 15);
            lblClassInfo.TabIndex = 3;
            lblClassInfo.Text = "Class:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(14, 130);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(34, 15);
            lblDate.TabIndex = 4;
            lblDate.Text = "Date:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(14, 162);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(70, 15);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Description:";
            // 
            // MontgomeryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 519);
            Controls.Add(lblDescription);
            Controls.Add(lblDate);
            Controls.Add(lblClassInfo);
            Controls.Add(lblPhase);
            Controls.Add(lblStudentName);
            Controls.Add(lblProjectName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "MontgomeryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Info";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblProjectName;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Label lblPhase;
        private System.Windows.Forms.Label lblClassInfo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblDescription;
    }
}

