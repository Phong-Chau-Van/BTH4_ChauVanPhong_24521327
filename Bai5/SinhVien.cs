using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    public class SinhVien
    {
        public string MSSV { get; set; }
        public string TenSV { get; set; }
        public string Khoa { get; set; }
        public float DiemTB { get; set; }

        public SinhVien() { }

        public SinhVien(string mssv, string ten, string khoa, float diem)
        {
            MSSV = mssv;
            TenSV = ten;
            Khoa = khoa;
            DiemTB = diem;
        }
    }
}
