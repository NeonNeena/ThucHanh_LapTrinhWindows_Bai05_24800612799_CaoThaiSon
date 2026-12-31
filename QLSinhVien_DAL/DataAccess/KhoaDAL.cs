using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL;

namespace QuanLySinhVien.DAL.DataAccess
{
    internal class KhoaDAL
    {
        public List<Khoa> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas
                .AsNoTracking()
                .OrderBy(k => k.TenKhoa)
                .ToList();
        }

        public Khoa? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas
                .AsNoTracking()
                .FirstOrDefault(k => k.Id == id);
        }

        public bool KiemTraTrungTen(string tenKhoa, int? idLoaiTru = null)
        {
            using var db = new QuanLySinhVienDbContext();

            string normalized = tenKhoa.Trim().ToLower();

            return db.Khoas.Any(k =>
                k.TenKhoa.Trim().ToLower() == normalized &&
                (!idLoaiTru.HasValue || k.Id != idLoaiTru.Value));
        }

        public void ThemMoi(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        public void CapNhat(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();

            // Bước 1: Tìm bản ghi GỐC theo khoa.Id
            Khoa? khoaTrongDb = db.Khoas.FirstOrDefault(k => k.Id == khoa.Id);

            // Bước 2: Ném ngoại lệ nếu không tìm thấy để BLL/UI xử lý rõ ràng
            if (khoaTrongDb is null)
            {
                throw new KeyNotFoundException($"Không tìm thấy khoa có Id = {khoa.Id}.");
            }

            // Bước 3: Gán lại từng thuộc tính (không gán lại Id)
            khoaTrongDb.TenKhoa = khoa.TenKhoa;
            khoaTrongDb.NamThanhLap = khoa.NamThanhLap;
            khoaTrongDb.TongSoGiangVien = khoa.TongSoGiangVien;

            // Bước 4: Lưu thay đổi
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            Khoa? khoaTrongDb = db.Khoas.FirstOrDefault(k => k.Id == id);
            if (khoaTrongDb is null)
            {
                throw new KeyNotFoundException($"Không tìm thấy khoa có Id = {id}.");
            }

            db.Khoas.Remove(khoaTrongDb);
            db.SaveChanges();
        }

        public int DemSoSinhVienThuocKhoa(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Count(sv => sv.KhoaId == khoaId);
        }
    }
}
