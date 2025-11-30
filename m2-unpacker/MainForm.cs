using GMWare.M2.MArchive;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace m2_unpacker
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnBrowseAllData_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Bin files (*.bin)|*.bin|All files (*.*)|*.*";
                dialog.Title = "Select alldata.bin";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtAllDataPath.Text = dialog.FileName;

                    // Auto-populate other files if they exist in the same directory
                    string dir = Path.GetDirectoryName(dialog.FileName);
                    string psbPath = Path.Combine(dir, "alldata.psb.m");
                    string m2Path = Path.Combine(dir, "m2engage");

                    if (File.Exists(psbPath) && string.IsNullOrEmpty(txtPsbPath.Text))
                        txtPsbPath.Text = psbPath;

                    if (File.Exists(m2Path) && string.IsNullOrEmpty(txtM2EngagePath.Text))
                        txtM2EngagePath.Text = m2Path;

                    if (string.IsNullOrEmpty(txtOutputPath.Text))
                        txtOutputPath.Text = Path.Combine(dir, "Unpacked alldata.bin");
                }
            }
        }

        private void btnBrowsePsb_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "PSB files (*.psb.m)|*.psb.m|All files (*.*)|*.*";
                dialog.Title = "Select alldata.psb.m";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtPsbPath.Text = dialog.FileName;
                }
            }
        }

        private void btnBrowseM2Engage_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "All files (*.*)|*.*";
                dialog.Title = "Select m2engage";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtM2EngagePath.Text = dialog.FileName;
                }
            }
        }

        private void btnBrowseOutput_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select output directory";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtOutputPath.Text = dialog.SelectedPath;
                }
            }
        }

        private void LogMessage(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action<string>(LogMessage), message);
                return;
            }

            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }

        private void SetControlsEnabled(bool enabled)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(SetControlsEnabled), enabled);
                return;
            }

            txtAllDataPath.Enabled = enabled;
            txtPsbPath.Enabled = enabled;
            txtM2EngagePath.Enabled = enabled;
            txtOutputPath.Enabled = enabled;
            btnBrowseAllData.Enabled = enabled;
            btnBrowsePsb.Enabled = enabled;
            btnBrowseM2Engage.Enabled = enabled;
            btnBrowseOutput.Enabled = enabled;
            btnUnpack.Enabled = enabled;
        }

        private async void btnUnpack_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtAllDataPath.Text))
            {
                MessageBox.Show("Please select alldata.bin file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(txtAllDataPath.Text))
            {
                MessageBox.Show("alldata.bin file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPsbPath.Text))
            {
                MessageBox.Show("Please select alldata.psb.m file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(txtPsbPath.Text))
            {
                MessageBox.Show("alldata.psb.m file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtM2EngagePath.Text))
            {
                MessageBox.Show("Please select m2engage file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(txtM2EngagePath.Text))
            {
                MessageBox.Show("m2engage file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOutputPath.Text))
            {
                MessageBox.Show("Please select output directory.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Clear log and disable controls
            txtLog.Clear();
            SetControlsEnabled(false);

            try
            {
                LogMessage("Starting unpacking process...");

                await Task.Run(() =>
                {
                    UnpackFiles(txtAllDataPath.Text, txtPsbPath.Text, txtM2EngagePath.Text, txtOutputPath.Text);
                });

                LogMessage("Unpacking completed successfully!");
                MessageBox.Show("Unpacking completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                LogMessage($"Error: {ex.Message}");
                MessageBox.Show($"An error occurred:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }

        private void UnpackFiles(string alldataPath, string psbPath, string m2Path, string outputPath)
        {
            byte[] alldataKey = new byte[13];

            using (var m2Stream = new MemoryStream())
            using (var m2FileStream = File.OpenRead(m2Path))
            {
                LogMessage("Reading m2engage file...");
                m2FileStream.CopyTo(m2Stream);

                using (MD5 md5Hasher = MD5.Create())
                {
                    m2Stream.Seek(0, SeekOrigin.Begin);
                    LogMessage("Searching for decryption key...");

                    for (int i = 0; i < m2Stream.Length - alldataKey.Length; i += 4)
                    {
                        m2Stream.Seek(i, SeekOrigin.Begin);
                        m2Stream.Read(alldataKey, 0, alldataKey.Length);

                        foreach (var knownFile in Program.knownFiles)
                        {
                            if (md5Hasher.ComputeHash(alldataKey).SequenceEqual(knownFile.Value.KeyHash))
                            {
                                string keyString = Encoding.ASCII.GetString(alldataKey);
                                LogMessage($"{knownFile.Key} key found: {keyString}");

                                LogMessage($"Creating output directory: {outputPath}");
                                Directory.CreateDirectory(outputPath);

                                var packer = new MArchivePacker(knownFile.Value.CodecConstructor(), keyString, knownFile.Value.KeyLength);

                                LogMessage("Unpacking files from archive...");
                                AllDataPacker.UnpackFiles(psbPath, outputPath, packer);

                                LogMessage("Decompressing files...");
                                packer.DecompressDirectory(outputPath);

                                LogMessage("Unpacking complete!");
                                return;
                            }
                        }
                    }
                }

                throw new Exception("Decryption key not found in m2engage file.");
            }
        }
    }
}
