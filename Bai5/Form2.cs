using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public delegate void SendData(SinhVien sv);
    public partial class Form2 : Form
    {
        public SendData Sender;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbKhoa.SelectedIndex = 0; // Chọn mặc định khoa đầu tiên
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra dữ liệu nhập
                if (string.IsNullOrEmpty(txtMSSV.Text) || string.IsNullOrEmpty(txtTenSV.Text) || string.IsNullOrEmpty(txtDiemTB.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                    return;
                }

                // 2. Tạo đối tượng sinh viên mới
                SinhVien sv = new SinhVien();
                sv.MSSV = txtMSSV.Text;
                sv.TenSV = txtTenSV.Text;
                sv.Khoa = cmbKhoa.Text;

                // Validate điểm số
                if (!float.TryParse(txtDiemTB.Text, out float diem))
                {
                    MessageBox.Show("Điểm phải là số!", "Lỗi");
                    return;
                }
                sv.DiemTB = diem;

                // 3. Gửi dữ liệu về Form 1 thông qua Delegate
                if (Sender != null)
                {
                    Sender(sv);
                }

                // 4. Reset form để nhập tiếp (hoặc đóng form tùy yêu cầu)
                txtMSSV.Clear();
                txtTenSV.Clear();
                txtDiemTB.Clear();
                cmbKhoa.SelectedIndex = 0;
                txtMSSV.Focus();

                MessageBox.Show("Thêm mới thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    
}
}
