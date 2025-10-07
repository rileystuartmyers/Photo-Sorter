namespace Photo_Sorter
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.filePath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView1 = new System.Windows.Forms.ListView();
            this.folderNameCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.folderSizeCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.folderPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.fileListView = new System.Windows.Forms.ListView();
            this.fileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.addNewFolderButton = new System.Windows.Forms.Button();
            this.nextFileButton = new System.Windows.Forms.Button();
            this.previousFileButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.fileTransferLogStatus = new System.Windows.Forms.Label();
            this.refreshFoldersButton = new System.Windows.Forms.Button();
            this.chosenFileDestinationString = new System.Windows.Forms.Label();
            this.chooseFileDestinationButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.refreshFilesButton = new System.Windows.Forms.Button();
            this.chooseFileDirectoryButton = new System.Windows.Forms.Button();
            this.chosenFileDirectoryString = new System.Windows.Forms.Label();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // filePath
            // 
            this.filePath.Text = "";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.folderNameCol,
            this.folderSizeCol,
            this.folderPath});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(574, 34);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(217, 330);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            // 
            // folderNameCol
            // 
            this.folderNameCol.Text = "Folder";
            // 
            // folderSizeCol
            // 
            this.folderSizeCol.Text = "Size  ";
            this.folderSizeCol.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // folderPath
            // 
            this.folderPath.Text = "";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Photo_Sorter.Properties.Resources.placeholderImage;
            this.pictureBox1.Location = new System.Drawing.Point(128, 34);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(440, 330);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 800F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel6, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 67F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 8;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 3;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80.9816F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 223F));
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel4, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.fileListView, 0, 1);
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel3, 2, 2);
            this.tableLayoutPanel6.Controls.Add(this.fileTransferLogStatus, 1, 2);
            this.tableLayoutPanel6.Controls.Add(this.pictureBox1, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.listView1, 2, 1);
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel7, 2, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 3;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.446866F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.55313F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(794, 444);
            this.tableLayoutPanel6.TabIndex = 12;
            this.tableLayoutPanel6.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel6_Paint);
            // 
            // fileListView
            // 
            this.fileListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.fileName,
            this.filePath});
            this.fileListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileListView.HideSelection = false;
            this.fileListView.Location = new System.Drawing.Point(3, 34);
            this.fileListView.MultiSelect = false;
            this.fileListView.Name = "fileListView";
            this.fileListView.Size = new System.Drawing.Size(119, 330);
            this.fileListView.TabIndex = 8;
            this.fileListView.UseCompatibleStateImageBehavior = false;
            this.fileListView.View = System.Windows.Forms.View.SmallIcon;
            this.fileListView.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.fileListView_ItemSelectionChanged);
            this.fileListView.SelectedIndexChanged += new System.EventHandler(this.fileListView_SelectedIndexChanged);
            // 
            // fileName
            // 
            this.fileName.Text = "File Name";
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 3;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 81F));
            this.tableLayoutPanel7.Controls.Add(this.addNewFolderButton, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.nextFileButton, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.previousFileButton, 2, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(574, 3);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(217, 25);
            this.tableLayoutPanel7.TabIndex = 11;
            // 
            // addNewFolderButton
            // 
            this.addNewFolderButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.addNewFolderButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addNewFolderButton.Location = new System.Drawing.Point(3, 3);
            this.addNewFolderButton.Name = "addNewFolderButton";
            this.addNewFolderButton.Size = new System.Drawing.Size(68, 19);
            this.addNewFolderButton.TabIndex = 0;
            this.addNewFolderButton.Text = "New Folder";
            this.addNewFolderButton.UseVisualStyleBackColor = true;
            this.addNewFolderButton.Click += new System.EventHandler(this.addNewFolderButton_Click);
            // 
            // nextFileButton
            // 
            this.nextFileButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nextFileButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nextFileButton.Location = new System.Drawing.Point(77, 3);
            this.nextFileButton.Name = "nextFileButton";
            this.nextFileButton.Size = new System.Drawing.Size(56, 19);
            this.nextFileButton.TabIndex = 1;
            this.nextFileButton.Text = "Next File";
            this.nextFileButton.UseVisualStyleBackColor = true;
            this.nextFileButton.Click += new System.EventHandler(this.nextFileButton_Click);
            // 
            // previousFileButton
            // 
            this.previousFileButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previousFileButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.previousFileButton.Location = new System.Drawing.Point(139, 3);
            this.previousFileButton.Name = "previousFileButton";
            this.previousFileButton.Size = new System.Drawing.Size(75, 19);
            this.previousFileButton.TabIndex = 2;
            this.previousFileButton.Text = "Previous File";
            this.previousFileButton.UseVisualStyleBackColor = true;
            this.previousFileButton.Click += new System.EventHandler(this.previousFileButton_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(227, 449);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(8, 8);
            this.tableLayoutPanel2.TabIndex = 9;
            // 
            // fileTransferLogStatus
            // 
            this.fileTransferLogStatus.AutoSize = true;
            this.fileTransferLogStatus.Dock = System.Windows.Forms.DockStyle.Left;
            this.fileTransferLogStatus.Location = new System.Drawing.Point(128, 367);
            this.fileTransferLogStatus.Name = "fileTransferLogStatus";
            this.fileTransferLogStatus.Size = new System.Drawing.Size(25, 77);
            this.fileTransferLogStatus.TabIndex = 9;
            this.fileTransferLogStatus.Text = "___";
            // 
            // refreshFoldersButton
            // 
            this.refreshFoldersButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.refreshFoldersButton.Location = new System.Drawing.Point(3, 46);
            this.refreshFoldersButton.Name = "refreshFoldersButton";
            this.refreshFoldersButton.Size = new System.Drawing.Size(211, 22);
            this.refreshFoldersButton.TabIndex = 10;
            this.refreshFoldersButton.Text = "Refresh Listed Folders";
            this.refreshFoldersButton.UseVisualStyleBackColor = true;
            this.refreshFoldersButton.Click += new System.EventHandler(this.refreshFoldersButton_Click);
            // 
            // chosenFileDestinationString
            // 
            this.chosenFileDestinationString.AutoSize = true;
            this.chosenFileDestinationString.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chosenFileDestinationString.Location = new System.Drawing.Point(3, 28);
            this.chosenFileDestinationString.Name = "chosenFileDestinationString";
            this.chosenFileDestinationString.Size = new System.Drawing.Size(211, 15);
            this.chosenFileDestinationString.TabIndex = 9;
            this.chosenFileDestinationString.Text = "___";
            // 
            // chooseFileDestinationButton
            // 
            this.chooseFileDestinationButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chooseFileDestinationButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.chooseFileDestinationButton.Location = new System.Drawing.Point(3, 3);
            this.chooseFileDestinationButton.Name = "chooseFileDestinationButton";
            this.chooseFileDestinationButton.Size = new System.Drawing.Size(211, 22);
            this.chooseFileDestinationButton.TabIndex = 6;
            this.chooseFileDestinationButton.Text = "Choose Destination:";
            this.chooseFileDestinationButton.UseVisualStyleBackColor = true;
            this.chooseFileDestinationButton.Click += new System.EventHandler(this.chooseFileDestinationButton_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.16822F));
            this.tableLayoutPanel3.Controls.Add(this.chooseFileDestinationButton, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.chosenFileDestinationString, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.refreshFoldersButton, 0, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(574, 370);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(217, 71);
            this.tableLayoutPanel3.TabIndex = 7;
            this.tableLayoutPanel3.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel3_Paint);
            // 
            // refreshFilesButton
            // 
            this.refreshFilesButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.refreshFilesButton.Location = new System.Drawing.Point(3, 47);
            this.refreshFilesButton.Name = "refreshFilesButton";
            this.refreshFilesButton.Size = new System.Drawing.Size(113, 21);
            this.refreshFilesButton.TabIndex = 9;
            this.refreshFilesButton.Text = "Refresh Listed Files";
            this.refreshFilesButton.UseVisualStyleBackColor = true;
            this.refreshFilesButton.Click += new System.EventHandler(this.refreshFilesButton_Click);
            // 
            // chooseFileDirectoryButton
            // 
            this.chooseFileDirectoryButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chooseFileDirectoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.chooseFileDirectoryButton.Location = new System.Drawing.Point(3, 3);
            this.chooseFileDirectoryButton.Name = "chooseFileDirectoryButton";
            this.chooseFileDirectoryButton.Size = new System.Drawing.Size(113, 24);
            this.chooseFileDirectoryButton.TabIndex = 4;
            this.chooseFileDirectoryButton.Text = "Choose Directory:";
            this.chooseFileDirectoryButton.UseMnemonic = false;
            this.chooseFileDirectoryButton.UseVisualStyleBackColor = true;
            this.chooseFileDirectoryButton.Click += new System.EventHandler(this.chooseFileDirectoryButton_Click);
            // 
            // chosenFileDirectoryString
            // 
            this.chosenFileDirectoryString.AutoSize = true;
            this.chosenFileDirectoryString.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chosenFileDirectoryString.Location = new System.Drawing.Point(3, 30);
            this.chosenFileDirectoryString.Name = "chosenFileDirectoryString";
            this.chosenFileDirectoryString.Size = new System.Drawing.Size(113, 14);
            this.chosenFileDirectoryString.TabIndex = 8;
            this.chosenFileDirectoryString.Text = "___";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.chosenFileDirectoryString, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.chooseFileDirectoryButton, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.refreshFilesButton, 0, 2);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 370);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(119, 71);
            this.tableLayoutPanel4.TabIndex = 10;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Photo Sorter";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Scroll += new System.Windows.Forms.ScrollEventHandler(this.MainForm_Scroll);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button chooseFileDirectoryButton;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader folderNameCol;
        private System.Windows.Forms.ColumnHeader folderSizeCol;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.ListView fileListView;
        private System.Windows.Forms.ColumnHeader fileName;
        private System.Windows.Forms.ColumnHeader folderPath;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.ColumnHeader filePath;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.Button addNewFolderButton;
        private System.Windows.Forms.Button nextFileButton;
        private System.Windows.Forms.Button previousFileButton;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label chosenFileDirectoryString;
        private System.Windows.Forms.Button chooseFileDirectoryButton;
        private System.Windows.Forms.Button refreshFilesButton;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button chooseFileDestinationButton;
        private System.Windows.Forms.Label chosenFileDirectoryString;
        private System.Windows.Forms.Label chosenFileDestinationString;
        private System.Windows.Forms.Button refreshFoldersButton;
        private System.Windows.Forms.Label fileTransferLogStatus;
    }
}

