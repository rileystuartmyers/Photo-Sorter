using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Photo_Sorter
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();

            listView1.View = View.Details;
            fileListView.View = View.Details;

            resizelistViewColumnHeaders();
            resizefileListViewColumnHeaders();

            /*
             * These variables are assigned for testing purposes:

            string sourcePath = "C:\\Users\\derpA\\Desktop\\A_source";
            string destPath = "C:\\Users\\derpA\\Desktop\\A_dest";
            chosenFileDirectoryString.Text = sourcePath;
            chosenFileDestinationString.Text = destPath;
            populatefileListViewWithFileNames(sourcePath);
            populateListView1WithFolderNames(destPath);

            */


        }

        private void resizefileListViewColumnHeaders()
        {
            int fileListViewWidth = fileListView.Width;
            fileListView.Columns[1].Width = 0;
            fileListView.Columns[0].Width = fileListViewWidth;

            return;

        }
        private void resizelistViewColumnHeaders(double percentage = 0.60)
        {
            int listView1Width = listView1.Width;
            listView1.Columns[2].Width = 0;
            listView1.Columns[1].Width = (int)(listView1Width * (1.0 - percentage));
            listView1.Columns[0].Width = (int)(listView1Width * percentage);
            listView1.Columns[1].Width = (int)(listView1Width * (1 - percentage));

            return;

        }

        private void populatefileListViewWithFileNames(string sourceDir)
        {

            fileListView.Items.Clear();

            if (string.IsNullOrWhiteSpace(sourceDir) || !System.IO.Directory.Exists(sourceDir))
            {

                return;

            }

            try
            {

                var files = System.IO.Directory.GetFiles(sourceDir, "*.*", System.IO.SearchOption.AllDirectories);

                foreach (var file in files)
                {
                
                    string filePath = file;
                    string fileName = System.IO.Path.GetFileName(filePath);
                    long fileSize = new System.IO.FileInfo(filePath).Length;

                    var item = new ListViewItem(fileName);
                    item.SubItems.Add(filePath);
                    //item.SubItems.Add(fileSize.ToString());
                    fileListView.Items.Add(item);

                }

                if (fileListView.Items.Count > 0)
                {

                    fileListView.Items[0].Selected = true;
                    fileListView.Select();

                    string filePath = fileListView.Items[0].SubItems[1].Text;

                    if (IsImageFile(filePath))
                    {

                        try
                        {

                            if (pictureBox1.Image != null)
                            {

                                pictureBox1.Image.Dispose();
                                pictureBox1.Image = null;

                            }

                            pictureBox1.Image = Image.FromFile(filePath);

                        }
                        catch (Exception ex)
                        {

                            fileTransferLogStatus.Text = "Could not load image: " + ex.Message;

                        }

                    }

                }

            } catch (Exception e)
            {

                fileTransferLogStatus.Text = "Error reading files: " + e.Message;

            }

            resizefileListViewColumnHeaders();

        }
        private void populateListView1WithFolderNames(string sourceDir)
        {
            listView1.Items.Clear();

            if (string.IsNullOrWhiteSpace(sourceDir) || !System.IO.Directory.Exists(sourceDir))
            {
                return;
            }

            try
            {

                var subfolders = System.IO.Directory.GetDirectories(sourceDir);
                foreach (var folder in subfolders)
                {

                    string folderName = System.IO.Path.GetFileName(folder);
                    int fileCount = System.IO.Directory.GetFiles(folder).Length;

                    var item = new ListViewItem(folderName);
                    item.SubItems.Add(fileCount.ToString());
                    item.SubItems.Add(folder);
                    listView1.Items.Add(item);

                }
            } catch (Exception e)
            {

                fileTransferLogStatus.Text = "Error reading folders: " + e.Message;

            }
        }

        private void chooseFileDirectoryButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {

                dialog.Description = "Select a directory:";
                dialog.ShowNewFolderButton = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {

                    string selectedPath = dialog.SelectedPath;
                    chosenFileDirectoryString.Text = selectedPath;
                    populatefileListViewWithFileNames(selectedPath);

                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void chooseFileDestinationButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {

                dialog.Description = "Select a directory:";
                dialog.ShowNewFolderButton = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                {

                    string selectedPath = dialog.SelectedPath;
                    chosenFileDestinationString.Text = selectedPath;
                    populateListView1WithFolderNames(selectedPath);
                    listView1.Sort();

                }

            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {

            resizelistViewColumnHeaders();
            resizefileListViewColumnHeaders();

            return;

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void fileListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private bool IsImageFile(string filePath)
        {

            string[] extensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff" };
            string ext = System.IO.Path.GetExtension(filePath).ToLowerInvariant();
            return extensions.Contains(ext);
            
        }
        private void fileListView_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {

            if (fileListView.SelectedItems.Count > 0)
            {

                var selectedItem = fileListView.SelectedItems[0];
                string fileName = selectedItem.Text;
                string filePath = selectedItem.SubItems[1].Text;

                if (IsImageFile(filePath))
                {

                    try
                    {

                        if (pictureBox1.Image != null)
                        {

                            pictureBox1.Image.Dispose();
                            pictureBox1.Image = null;

                        }

                        pictureBox1.Image = Image.FromFile(filePath);

                    } catch (Exception ex)
                    {

                        fileTransferLogStatus.Text = "Could not load image: " + ex.Message;

                    }

                } else
                {

                    pictureBox1.Image = null;

                }
            

            } 

        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {

            if (listView1.SelectedItems.Count > 0)
            {

                var selectedItem = listView1.SelectedItems[0];
                fileTransferLogStatus.Text = selectedItem.SubItems[2].Text;

                if (fileListView.SelectedItems.Count > 0)
                {

                    int selectedFileIndex = fileListView.SelectedItems[0].Index;
                    MoveSelectedFileToSelectedFolder();

                    if (selectedFileIndex >= fileListView.Items.Count)
                    {

                        selectedFileIndex = fileListView.Items.Count - 1;
                        
                    } else if (fileListView.Items.Count == 0)
                    {

                        selectedFileIndex = 0;

                    }


                    if (fileListView.Items.Count > 0)
                    {

                        fileListView.Items[selectedFileIndex].Selected = true;
                        fileListView.Select();

                    }

                }
            }
        }

        private void MoveSelectedFileToSelectedFolder()
        {

            var fileItem = fileListView.SelectedItems[0];
            string sourceFilePath = fileItem.SubItems[1].Text;
            string fileName = fileItem.Text;

            var folderItem = listView1.SelectedItems[0];
            string destFolderPath = folderItem.SubItems[2].Text;

            string destFilePath = System.IO.Path.Combine(destFolderPath, fileName);

            try
            {

                if (pictureBox1.Image != null)
                {

                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;

                }

                System.IO.File.Move(sourceFilePath, destFilePath);

                int selectedFileIndex = fileListView.SelectedItems[0].Index;
                fileListView.Items.RemoveAt(selectedFileIndex);
               
                //populatefileListViewWithFileNames(chosenFileDirectoryString.Text);

                int folderSize;
                if (int.TryParse(folderItem.SubItems[1].Text, out folderSize))
                {

                    folderSize += 1;
                    folderItem.SubItems[1].Text = folderSize.ToString();

                } else
                {

                    folderItem.SubItems[1].Text = "1";

                }

                fileTransferLogStatus.Text = ($"Moved '{fileName}' to '{destFolderPath}'");

            } catch (Exception e)
            {

                fileTransferLogStatus.Text = "Error moving file: " + e.Message;

            }

        }

        private void MainForm_Scroll(object sender, ScrollEventArgs e)
        {

        }


        private void addNewFolderButton_Click(object sender, EventArgs e)
        {

            if (chosenFileDestinationString.Text == "___" || chosenFileDestinationString.Text == "")
            {

                return;

            }

            NewFolderForm newFolder = new NewFolderForm();
            newFolder.setFileDestinationFolder(chosenFileDestinationString.Text);
            newFolder.ShowDialog();

            populateListView1WithFolderNames(chosenFileDestinationString.Text);

        }
        private void previousFileButton_Click(object sender, EventArgs e)
        {

            if (fileListView.Items.Count == 0)
            {

                return;

            } else if ( (fileListView.SelectedItems.Count == 0) || (fileListView.SelectedIndices[0] == 0) ) {

                fileListView.Items[fileListView.Items.Count - 1].Selected = true;

            } else
            {

                int selectedIndex = fileListView.SelectedIndices[0];
                int prevIndex = selectedIndex - 1;
                fileListView.Items[prevIndex].Selected = true;

            }

            fileListView.Select();

        }

        private void nextFileButton_Click(object sender, EventArgs e)
        {

            if (fileListView.Items.Count == 0)
            {

                return;

            } else if ( (fileListView.SelectedItems.Count == 0) || (fileListView.SelectedIndices[0] == fileListView.Items.Count - 1) )
            {

                fileListView.Items[0].Selected = true;

            } else
            {

                int selectedIndex = fileListView.SelectedIndices[0];
                int nextIndex = selectedIndex + 1;
                fileListView.Items[nextIndex].Selected = true;

            }

            fileListView.Select();

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void refreshFilesButton_Click(object sender, EventArgs e)
        {

            populatefileListViewWithFileNames(chosenFileDirectoryString.Text);

        }

        private void refreshFoldersButton_Click(object sender, EventArgs e)
        {

            populateListView1WithFolderNames(chosenFileDestinationString.Text);

        }
    }
}
