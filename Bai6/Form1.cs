using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class frmFileCopy : Form
    {
        public frmFileCopy()
        {
            InitializeComponent();
            toolTip1.IsBalloon = true;
        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtSource.Text = fbd.SelectedPath;
                }
            }
        }

        private void btnBrowseDest_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtDest.Text = fbd.SelectedPath;
                }
            }
        }

        private async void btnCopy_Click(object sender, EventArgs e)
        {
            string sourceDir = txtSource.Text;
            string destDir = txtDest.Text;
            if (string.IsNullOrEmpty(sourceDir) || string.IsNullOrEmpty(destDir))
            {
                MessageBox.Show("Vui long chon day du thu muc nguon va thu muc dich!", "Loi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Directory.Exists(sourceDir))
            {
                MessageBox.Show("Thu muc nguon khong ton tai", "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            string[] files = Directory.GetFiles(sourceDir);
            int totalFiles = files.Length;

            if (totalFiles == 0)
            {
                MessageBox.Show("Thu muc nguon trong", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = totalFiles;
            progressBar1.Value = 0;
            btnCopy.Enabled = false;

            int count = 0;
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(destDir, fileName);

                lblStatus.Text = $"Đang Sao Chép: {fileName}";

                toolTip1.SetToolTip(progressBar1, $"Đang chép: {fileName}");

                try
                {
                    await Task.Run(() => File.Copy(file, destFile, true));
                    await Task.Delay(100);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi chép file {fileName}: {ex.Message}");
                }

                count++;
                progressBar1.Value = count;
            }

            lblStatus.Text = "Trạng thái: Đã hoàn tất!";
            toolTip1.SetToolTip(progressBar1, "Hoàn tất");
            MessageBox.Show("Sao chép thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnCopy.Enabled = true;
            progressBar1.Value = 0; 
        }
    }
}
