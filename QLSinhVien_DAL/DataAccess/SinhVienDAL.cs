using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL; // Đổi lại đúng namespace chứa SinhVien và QuanLySinhVienDbContext nếu khác

namespace QuanLySinhVien.DAL.DataAccess
{
    internal class SinhVienDAL
    {
        public List<SinhVien> LayDanhSach()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
                .AsNoTracking()
                .Include(sv => sv.Khoa)
                .OrderBy(sv => sv.MaSV)
                .ToList();
        }

        public SinhVien? LayTheoId(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
                .AsNoTracking()
                .Include(sv => sv.Khoa)
                .FirstOrDefault(sv => sv.Id == id);
        }

        public bool KiemTraTrungMa(string maSV)
        {
            using var db = new QuanLySinhVienDbContext();
            string normalized = maSV.Trim().ToUpper();
            return db.SinhViens.Any(sv => sv.MaSV.Trim().ToUpper() == normalized);
        }

        public void ThemMoi(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Add(sv);
            db.SaveChanges();
        }

        public void CapNhat(SinhVien sv)
        {
            using var db = new QuanLySinhVienDbContext();

            // Bước 1: Tìm lại bản ghi GỐC trong database theo sv.Id
            SinhVien? svTrongDb = db.SinhViens.FirstOrDefault(x => x.Id == sv.Id);

            if (svTrongDb == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy sinh viên có Id = {sv.Id}.");
            }

            // Bước 2: Gán lại từng thuộc tính (không gán lại Id và MaSV)
            svTrongDb.HoTen = sv.HoTen;
            svTrongDb.NgaySinh = sv.NgaySinh;
            svTrongDb.GioiTinh = sv.GioiTinh;
            svTrongDb.Email = sv.Email;
            svTrongDb.SoDienThoai = sv.SoDienThoai;
            svTrongDb.DiaChi = sv.DiaChi;
            svTrongDb.KhoaId = sv.KhoaId;
            svTrongDb.DiemTB = sv.DiemTB;

            // Bước 3: Lưu thay đổi
            db.SaveChanges();
        }

        public void Xoa(int id)
        {
            using var db = new QuanLySinhVienDbContext();

            SinhVien? svTrongDb = db.SinhViens.FirstOrDefault(sv => sv.Id == id);
            if (svTrongDb == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy sinh viên có Id = {id}.");
            }

            db.SinhViens.Remove(svTrongDb);
            db.SaveChanges();
        }

        public List<SinhVien> TimKiem(string? tuKhoaVanBan, int? khoaId,
            double diemTu, double diemDen, bool baoGomChuaCoDiem)
        {
            using var db = new QuanLySinhVienDbContext();

            // Bước 1: Bắt đầu truy vấn với Include và AsNoTracking
            IQueryable<SinhVien> truyVan = db.SinhViens
                .AsNoTracking()
                .Include(sv => sv.Khoa);

            // Bước 2: Lọc theo từ khóa (MaSV hoặc HoTen, không phân biệt hoa/thường)
            if (!string.IsNullOrWhiteSpace(tuKhoaVanBan))
            {
                string tuKhoa = tuKhoaVanBan.Trim().ToLower();
                truyVan = truyVan.Where(sv =>
                    sv.MaSV.ToLower().Contains(tuKhoa) ||
                    sv.HoTen.ToLower().Contains(tuKhoa));
            }

            // Bước 3: Lọc theo Khoa
            if (khoaId.HasValue)
            {
                truyVan = truyVan.Where(sv => sv.KhoaId == khoaId.Value);
            }

            // Bước 4: Đưa về bộ nhớ rồi lọc DiemTB (xử lý rõ ràng trường hợp null)
            var danhSach = truyVan
                .OrderBy(sv => sv.MaSV)
                .ToList();

            return danhSach
                .Where(sv =>
                    (sv.DiemTB.HasValue && sv.DiemTB.Value >= diemTu && sv.DiemTB.Value <= diemDen) ||
                    (baoGomChuaCoDiem && !sv.DiemTB.HasValue))
                .ToList();
        }
    }
}