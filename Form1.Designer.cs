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
            System.Windows.Forms.ColumnHeader filePath;
            this.chooseFileDirectoryButton = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.folderNameCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.folderSizeCol = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.chooseFileDestinationButton = new System.Windows.Forms.Button();
            this.chosenFileDirectoryString = new System.Windows.Forms.Label();
            this.chosenFileDestinationString = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.fileListView = new System.Windows.Forms.ListView();
            this.fileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.folderPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.fileTransferLogStatus = new System.Windows.Forms.Label();
            filePath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // chooseFileDirectoryButton
            // 
            this.chooseFileDirectoryButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F);
            this.chooseFileDirectoryButton.Location = new System.Drawing.Point(3, 3);
            this.chooseFileDirectoryButton.Name = "chooseFileDirectoryButton";
            this.chooseFileDirectoryButton.Size = new System.Drawing.Size(70, 22);
            this.chooseFileDirectoryButton.TabIndex = 4;
            this.chooseFileDirectoryButton.Text = "Choose Directory:";
            this.chooseFileDirectoryButton.UseMnemonic = false;
            this.chooseFileDirectoryButton.UseVisualStyleBackColor = true;
            this.chooseFileDirectoryButton.Click += new System.EventHandler(this.chooseFileDirectoryButton_Click);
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
            this.listView1.Location = new System.Drawing.Point(3, 3);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(128, 377);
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
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(137, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(458, 377);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.375F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.625F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 201F));
            this.tableLayoutPanel1.Controls.Add(this.pictureBox1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.listView1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.fileListView, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.fileTransferLogStatus, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 67F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 8;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59.39086F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.60914F));
            this.tableLayoutPanel3.Controls.Add(this.chooseFileDirectoryButton, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.chooseFileDestinationButton, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.chosenFileDirectoryString, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.chosenFileDestinationString, 1, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 386);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(128, 61);
            this.tableLayoutPanel3.TabIndex = 7;
            // 
            // chooseFileDestinationButton
            // 
            this.chooseFileDestinationButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F);
            this.chooseFileDestinationButton.Location = new System.Drawing.Point(3, 33);
            this.chooseFileDestinationButton.Name = "chooseFileDestinationButton";
            this.chooseFileDestinationButton.Size = new System.Drawing.Size(70, 21);
            this.chooseFileDestinationButton.TabIndex = 6;
            this.chooseFileDestinationButton.Text = "Choose Destination:";
            this.chooseFileDestinationButton.UseVisualStyleBackColor = true;
            this.chooseFileDestinationButton.Click += new System.EventHandler(this.chooseFileDestinationButton_Click);
            // 
            // chosenFileDirectoryString
            // 
            this.chosenFileDirectoryString.AutoSize = true;
            this.chosenFileDirectoryString.Dock = System.Windows.Forms.DockStyle.Left;
            this.chosenFileDirectoryString.Location = new System.Drawing.Point(79, 0);
            this.chosenFileDirectoryString.Name = "chosenFileDirectoryString";
            this.chosenFileDirectoryString.Size = new System.Drawing.Size(25, 30);
            this.chosenFileDirectoryString.TabIndex = 8;
            this.chosenFileDirectoryString.Text = "___";
            // 
            // chosenFileDestinationString
            // 
            this.chosenFileDestinationString.AutoSize = true;
            this.chosenFileDestinationString.Location = new System.Drawing.Point(79, 30);
            this.chosenFileDestinationString.Name = "chosenFileDestinationString";
            this.chosenFileDestinationString.Size = new System.Drawing.Size(25, 13);
            this.chosenFileDestinationString.TabIndex = 9;
            this.chosenFileDestinationString.Text = "___";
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
            // fileListView
            // 
            this.fileListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.fileName,
            filePath});
            this.fileListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileListView.HideSelection = false;
            this.fileListView.Location = new System.Drawing.Point(601, 3);
            this.fileListView.MultiSelect = false;
            this.fileListView.Name = "fileListView";
            this.fileListView.Size = new System.Drawing.Size(196, 377);
            this.fileListView.TabIndex = 8;
            this.fileListView.UseCompatibleStateImageBehavior = false;
            this.fileListView.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.fileListView_ItemSelectionChanged);
            this.fileListView.SelectedIndexChanged += new System.EventHandler(this.fileListView_SelectedIndexChanged);
            // 
            // fileName
            // 
            this.fileName.Text = "File Name";
            // 
            // filePath
            // 
            filePath.Text = "";
            // 
            // folderPath
            // 
            this.folderPath.Text = "";
            // 
            // fileTransferLogStatus
            // 
            this.fileTransferLogStatus.AutoSize = true;
            this.fileTransferLogStatus.Dock = System.Windows.Forms.DockStyle.Left;
            this.fileTransferLogStatus.Location = new System.Drawing.Point(137, 383);
            this.fileTransferLogStatus.Name = "fileTransferLogStatus";
            this.fileTransferLogStatus.Size = new System.Drawing.Size(25, 67);
            this.fileTransferLogStatus.TabIndex = 9;
            this.fileTransferLogStatus.Text = "___";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Scroll += new System.Windows.Forms.ScrollEventHandler(this.MainForm_Scroll);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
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
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button chooseFileDestinationButton;
        private System.Windows.Forms.Label chosenFileDirectoryString;
        private System.Windows.Forms.Label chosenFileDestinationString;
        private System.Windows.Forms.ListView fileListView;
        private System.Windows.Forms.ColumnHeader fileName;
        private System.Windows.Forms.ColumnHeader folderPath;
        private System.Windows.Forms.Label fileTransferLogStatus;
    }
}

