using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Numerics;
using static DSA_cipher.Functions;
using static DSA_cipher.GlobalVariables;
using System.Linq.Expressions;
using System.IO;
using System.CodeDom;
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Net;

namespace DSA_cipher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ExportKeys_button.Enabled = false;
            FileCreationText_label.Text = TypeText_label.Text = FileNameText_label.Text = SizeLabelText_label.Text = "";
            CheckSign_button.Enabled = false;
            Sign_button.Enabled = false;
            CheckSign_textBox.Enabled = false;
            Sign_textBox.Enabled = false;
        }

        private void Random_button_Click(object sender, EventArgs e)
        {
            BigInteger a;
            BigInteger b;

            do
            {
                a = GeneratePrimeRandomNumber();
                b = GeneratePrimeRandomNumber();
            }
            while (a == b);

            InitConstant(a,b);

            textBoxPrvocisloP.Text = a.ToString();
            textBoxPrvocisloQ.Text = b.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Module: {module}\nPublic key: {public_key}\nPrivate key: {_private_key}", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Check_button_Click(object sender, EventArgs e)
        {
            if(textBoxPrvocisloP.Text == "" || textBoxPrvocisloP.Text == "") 
            {
                MessageBox.Show("Please, enter the numbers","Warning",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                BigInteger a = BigInteger.Parse(textBoxPrvocisloP.Text);
                BigInteger b = BigInteger.Parse(textBoxPrvocisloQ.Text);

                if (CheckPrimary(a, 20) && CheckPrimary(b, 20))
                {
                    MessageBox.Show("Keys were generated successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    InitConstant(a, b);
                    ExportKeys_button.Enabled = true;
                    textBoxPrvocisloP.Enabled = false;
                    textBoxPrvocisloQ.Enabled = false;
                    Random_button.Enabled = false;
                    Check_button.Enabled = false;

                    CheckSign_textBox.Enabled = true;
                    Sign_textBox.Enabled = true;
                    CheckSign_button.Enabled = true;
                    Sign_button.Enabled = true;
                }
                else MessageBox.Show("Error generated keys","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch 
            {
                MessageBox.Show("Wrong format numbers", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void Change_button_Click(object sender, EventArgs e)
        {
            textBoxPrvocisloP.Enabled = true;
            textBoxPrvocisloQ.Enabled = true;
            Random_button.Enabled = true;
            Check_button.Enabled = true;
            ExportKeys_button.Enabled = false;
            _private_key = 0;
            public_key = 0;
            eiler_func = 0;
            module = 0;
            textBoxPrvocisloP.Text = ""; 
            textBoxPrvocisloQ.Text = "";
            FileCreationText_label.Text = TypeText_label.Text = FileNameText_label.Text = SizeLabelText_label.Text = "";
            Sign_textBox.Text = "";
            CheckSign_textBox.Text = "";
            CheckSign_button.Enabled = false;
            Sign_button.Enabled = false;
            CheckSign_textBox.Enabled = false;
            Sign_textBox.Enabled = false;
        }

        private void ChooseKey_button_Click(object sender, EventArgs e)
        {
            using(FileDialog fileDialog = new OpenFileDialog()) 
            {
                fileDialog.Title = "Please choose a key.";
                // fileDialog.Filter = "";

                if(fileDialog.ShowDialog() == DialogResult.OK) 
                {
                    string filePath = fileDialog.FileName;
                    bool success = true;

                    switch (Path.GetExtension(filePath)) 
                    {
                        case ".pub":
                            ImportPublicKey(filePath);
                            break;
                        case ".priv":
                            ImportPrivateKey(filePath);
                            break;
                        default:
                            success = false;
                            MessageBox.Show("Wrong format key", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                    }

                    if (success) 
                    {
                        textBoxPrvocisloP.Enabled = false;
                        textBoxPrvocisloQ.Enabled = false;
                        Check_button.Enabled = false;
                        Random_button.Enabled = false;

                        CheckSign_textBox.Enabled = true;
                        CheckSign_button.Enabled = true;
                        Sign_button.Enabled = true;
                        Sign_textBox.Enabled = true;
                    }
                }
            }
        }

        private void ExportKeys_button_Click(object sender, EventArgs e)
        {
            if(_private_key != 0 && public_key != 0) 
            {
                string tempFilePath = Path.GetTempFileName();

                ExportPublicKey(tempFilePath);

                using(FileDialog fileDialog = new SaveFileDialog()) 
                {
                    fileDialog.Title = "Export public key";
                    fileDialog.Filter = "Public Key (*.pub)|*.pub";
                    fileDialog.DefaultExt = "pub";
                    fileDialog.AddExtension = true;

                    if (fileDialog.ShowDialog() == DialogResult.OK) 
                    {
                        File.Copy(tempFilePath, fileDialog.FileName, true);
                    }
                }

                ExportPrivateKey(tempFilePath);

                using (FileDialog fileDialog = new SaveFileDialog())
                {
                    fileDialog.Title = "Export private key";
                    fileDialog.Filter = "Private Key (*.priv)|*.priv";
                    fileDialog.DefaultExt = "priv";
                    fileDialog.AddExtension = true;

                    if (fileDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.Copy(tempFilePath, fileDialog.FileName, true);
                    }
                }

                File.Delete(tempFilePath);
            }
            else 
            {
                MessageBox.Show("Private key or Public is 0", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Sign_button_Click(object sender, EventArgs e)
        {
            string pathToFileForSign = "";
            string tempPathZipFile = Path.GetTempFileName();

            using (FileDialog fileDialog = new OpenFileDialog()) 
            {
                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    fileDialog.Title = "Choose file for sign";
                    pathToFileForSign = fileDialog.FileName;
                }

                if(pathToFileForSign == "") 
                {
                    MessageBox.Show("Error path", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            Sign_textBox.Text = pathToFileForSign;

            FileInfo fileInfo = new FileInfo(pathToFileForSign);
            long fileSizeBytes = fileInfo.Length;
            double fileSizeKB = Math.Round((double)fileSizeBytes / 1024, 2);

            FileNameText_label.Text = Path.GetFileName(pathToFileForSign);
            SizeLabelText_label.Text = $"{fileSizeKB}KB";
            FileCreationText_label.Text = File.GetCreationTime(pathToFileForSign).ToString();
            TypeText_label.Text = Path.GetExtension(pathToFileForSign);

            if (_private_key != 0 && module !=0)
            {
                string tmpSignPath = Sign(pathToFileForSign);
                string newTmpSignPath = Path.ChangeExtension(tmpSignPath, ".sign");
                File.Move(tmpSignPath, newTmpSignPath);
                tmpSignPath = newTmpSignPath;

                File.Delete(tempPathZipFile);

                using (ZipArchive zip = ZipFile.Open(tempPathZipFile, ZipArchiveMode.Create))
                {
                    zip.CreateEntryFromFile(pathToFileForSign, Path.GetFileName(pathToFileForSign));
                    zip.CreateEntryFromFile(tmpSignPath, Path.GetFileName(tmpSignPath));
                }

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Title = "Save ZIP-archive as";
                    saveFileDialog.Filter = "ZIP Files (*.zip)|*.zip";
                    saveFileDialog.DefaultExt = "zip";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        File.Copy(tempPathZipFile, saveFileDialog.FileName, overwrite: true);
                    }
                }

                File.Delete(tmpSignPath);
            }
            else MessageBox.Show("Private key or module is 0.");

            File.Delete(tempPathZipFile);
        }

        private void CheckSign_button_Click(object sender, EventArgs e)
        {
            if (public_key != 0 && module != 0)
            {
                string zipPath = "";

                using (FileDialog dialog = new OpenFileDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        zipPath = dialog.FileName;
                    }

                    if (zipPath == "")
                    {
                        MessageBox.Show("Error path", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                CheckSign_textBox.Text = zipPath;

                string tmpDirPath = Path.GetTempFileName();

                File.Delete(tmpDirPath);

                using (ZipArchive signZip = ZipFile.Open(zipPath, ZipArchiveMode.Read))
                {
                    signZip.ExtractToDirectory(tmpDirPath);
                }

                string fileSignPath = "";
                string fileOrigPath = "";

                foreach (string file in Directory.GetFiles(tmpDirPath))
                {
                    if (Path.GetExtension(file) == ".sign")
                    {
                        fileSignPath = file;
                    }
                    else fileOrigPath = file;
                }

                FileInfo fileInfo = new FileInfo(fileOrigPath);
                long fileSizeBytes = fileInfo.Length;
                double fileSizeKB = Math.Round((double)fileSizeBytes / 1024, 2);

                FileNameText_label.Text = Path.GetFileName(fileOrigPath);
                SizeLabelText_label.Text = $"{fileSizeKB}KB";
                FileCreationText_label.Text = File.GetCreationTime(fileOrigPath).ToString();
                TypeText_label.Text = Path.GetExtension(fileOrigPath);

                CheckSign(fileSignPath, fileOrigPath);

                File.Delete(fileSignPath);
                File.Delete(fileOrigPath);
                Directory.Delete(tmpDirPath);
            }
            else MessageBox.Show("Public key or module is 0.");
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
