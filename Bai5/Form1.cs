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
    public partial class Form1 : Form
    {
        private List<SinhVien> listSinhVien = new List<SinhVien>();
        public Form1()
        {
            InitializeComponent();
            BindGrid(listSinhVien);
        }

        private void BindGrid(List<SinhVien> list)
        {
            dgvSinhVien.Rows.Clear();
            int stt = 1;
            foreach (var item in list)
            {
                int index = dgvSinhVien.Rows.Add();
                dgvSinhVien.Rows[index].Cells[0].Value = stt++; // Số TT
                dgvSinhVien.Rows[index].Cells[1].Value = item.MSSV;
                dgvSinhVien.Rows[index].Cells[2].Value = item.TenSV;
                dgvSinhVien.Rows[index].Cells[3].Value = item.Khoa;
                dgvSinhVien.Rows[index].Cells[4].Value = item.DiemTB;
            }
        }

        private void NhanDuLieu(SinhVien sv)
        {
            // Thêm vào danh sách gốc
            listSinhVien.Add(sv);
            // Cập nhật lại giao diện
            BindGrid(listSinhVien);
        }

        private void MoFormThem()
        {
            Form2 frm = new Form2();
            // Gán hàm NhanDuLieu cho delegate của Form 2
            frm.Sender = new SendData(NhanDuLieu);
            frm.ShowDialog();
        }

        private void mnuThem_Click(object sender, EventArgs e)
        {
            MoFormThem();
        }

        private void btnThemStrip_Click(object sender, EventArgs e)
        {
            MoFormThem();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.ToLower(); // Chuyển về chữ thường

            if (string.IsNullOrWhiteSpace(keyword))
            {
                // Nếu ô tìm kiếm trống thì hiện lại toàn bộ danh sách
                BindGrid(listSinhVien);
            }
            else
            {
                // Lọc danh sách: Tìm những sinh viên có tên chứa từ khóa
                var listLoc = listSinhVien.Where(p => p.TenSV.ToLower().Contains(keyword)).ToList();

                // Hiển thị danh sách đã lọc
                BindGrid(listLoc);
            }
        }

        }
}
