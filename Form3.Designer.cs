namespace Photo_Sorter
{
    partial class NewFolderForm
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
            this.newFolderTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.newFolderEnterButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // newFolderTextBox
            // 
            this.newFolderTextBox.Location = new System.Drawing.Point(131, 41);
            this.newFolderTextBox.Name = "newFolderTextBox";
            this.newFolderTextBox.Size = new System.Drawing.Size(100, 20);
            this.newFolderTextBox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Folder Name:";
            // 
            // newFolderEnterButton
            // 
            this.newFolderEnterButton.Location = new System.Drawing.Point(156, 67);
            this.newFolderEnterButton.Name = "newFolderEnterButton";
            this.newFolderEnterButton.Size = new System.Drawing.Size(75, 23);
            this.newFolderEnterButton.TabIndex = 2;
            this.newFolderEnterButton.Text = "Add";
            this.newFolderEnterButton.UseVisualStyleBackColor = true;
            this.newFolderEnterButton.Click += new System.EventHandler(this.newFolderEnterButton_Click);
            // 
            // NewFolderForm
            // 
            this.AcceptButton = this.newFolderEnterButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(293, 113);
            this.Controls.Add(this.newFolderEnterButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.newFolderTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "NewFolderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Folder";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox newFolderTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button newFolderEnterButton;
    }
}