using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL
{
    internal class SinhVien
    {
        public int Id { get; set; }

        public string MaSV { get; set; } = string.Empty;

        public string HoTen { get; set; } = string.Empty;

        public DateTime NgaySinh { get; set; }

        public string GioiTinh { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? SoDienThoai { get; set; }

        public string? DiaChi { get; set; }

        public int KhoaId { get; set; }

        public double? DiemTB { get; set; }

        public Khoa? Khoa { get; set; }
    }
}