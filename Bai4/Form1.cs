using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Bai4
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFonts();
            LoadSizes();
            SetDefaultFormat();
        }

        private void LoadFonts()
        {
            InstalledFontCollection installedFonts = new InstalledFontCollection();
            foreach (FontFamily font in installedFonts.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }
        }

        private void LoadSizes()
        {
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbSizes.Items.Add(size);
            }
        }

        private void SetDefaultFormat()
        {
            // Kiểm tra font có tồn tại không trước khi set để tránh lỗi máy khác không có font này
            string defaultFont = "Tahoma";
            if (cmbFonts.Items.Contains("Tahoma"))
                cmbFonts.SelectedItem = "Tahoma";
            else if (cmbFonts.Items.Count > 0)
                cmbFonts.SelectedIndex = 0;

            cmbSizes.SelectedItem = 14;
            richTextBox1.Font = new Font(defaultFont, 14);
            currentFilePath = "";
        }

        private void mnuMoi_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            SetDefaultFormat();
            currentFilePath = "";
        }

        private void mnuMo_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    currentFilePath = openFileDialog1.FileName;
                    if (Path.GetExtension(currentFilePath).ToLower() == ".txt")
                    {
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                    }

                    // Cập nhật lại Font/Size trên toolbar
                    if (richTextBox1.SelectionFont != null)
                    {
                        cmbFonts.Text = richTextBox1.SelectionFont.Name;
                        cmbSizes.Text = richTextBox1.SelectionFont.Size.ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở file: " + ex.Message);
                }
            }
        }

        private void mnuLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                saveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveFileDialog1.DefaultExt = "rtf";

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog1.FileName;
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu văn bản mới thành công!", "Thông báo");
                }
            }
            else
            {
                try
                {
                    if (Path.GetExtension(currentFilePath).ToLower() == ".txt")
                        richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    else
                        richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);

                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu file: " + ex.Message);
                }
            }
        }

        private void mnuDinhDang_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                fontDialog1.Font = richTextBox1.SelectionFont;
            }

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
                cmbFonts.Text = fontDialog1.Font.Name;
                cmbSizes.Text = fontDialog1.Font.Size.ToString();
            }
        }

        private void ToggleFontStyle(FontStyle style)
        {
            Font currentFont = richTextBox1.SelectionFont;

            // Xử lý trường hợp bôi đen đoạn văn bản có nhiều font hỗn hợp (SelectionFont sẽ là null)
            // Ta sẽ lấy Font của toàn bộ RichTextBox làm chuẩn
            if (currentFont == null) currentFont = richTextBox1.Font;

            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
            {
                newStyle = currentFont.Style & ~style;
            }
            else
            {
                newStyle = currentFont.Style | style;
            }

            richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Bold);
        }

        // --- SỬA LỖI CHÍNH TẠI ĐÂY ---
        private void btnItalic_Click(object sender, EventArgs e)
        {
            // Code cũ của bạn: ToggleFontStyle(FontStyle.Bold); -> Sai, nó sẽ làm chữ đậm thay vì nghiêng
            // Code mới:
            ToggleFontStyle(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ToggleFontStyle(FontStyle.Underline);
        }

        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Nếu SelectionFont null (do chọn nhiều font), lấy font mặc định của RTB để tránh lỗi
                Font current = richTextBox1.SelectionFont;
                if (current == null) current = richTextBox1.Font;

                richTextBox1.SelectionFont = new Font(cmbFonts.Text, current.Size, current.Style);
            }
            catch { }
        }

        private void cmbSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Font current = richTextBox1.SelectionFont;
                if (current == null) current = richTextBox1.Font;

                float newSize = float.Parse(cmbSizes.Text);
                richTextBox1.SelectionFont = new Font(current.FontFamily, newSize, current.Style);
            }
            catch { }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e) => mnuMoi_Click(sender, e);
        private void btnOpen_Click(object sender, EventArgs e) => mnuMo_Click(sender, e);
        private void btnSave_Click(object sender, EventArgs e) => mnuLuu_Click(sender, e);
    }
}