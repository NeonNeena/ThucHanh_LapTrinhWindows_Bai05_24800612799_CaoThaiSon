using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL
{
    internal class Khoa
    {
        public int Id { get; set; }

        public string TenKhoa { get; set; } = string.Empty;

        public int NamThanhLap { get; set; }

        public int TongSoGiangVien { get; set; }

        public ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();
    }
}