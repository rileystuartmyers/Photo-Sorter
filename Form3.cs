using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Photo_Sorter
{
    public partial class NewFolderForm : Form
    {

        private string fileDestinationFolder;
        public NewFolderForm()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void newFolderEnterButton_Click(object sender, EventArgs e)
        {
            string folderName = newFolderTextBox.Text;

            if (folderName.Length <= 0)
            {

                MessageBox.Show("Invalid name provided.");

            }

            string fullFolderPath = System.IO.Path.Combine(this.fileDestinationFolder, folderName);

            try
            {

                System.IO.Directory.CreateDirectory(fullFolderPath);
                this.Close();

            } catch (Exception ex)
            {

                MessageBox.Show("Error creating folder: " + ex.Message);

            }


        }

        public void setFileDestinationFolder(string path)
        {

            this.fileDestinationFolder = path;
            
            return;

        }
    }
}
