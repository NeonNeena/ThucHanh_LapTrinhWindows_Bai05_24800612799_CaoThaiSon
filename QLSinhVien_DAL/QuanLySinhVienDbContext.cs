using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.DAL
{
    internal class QuanLySinhVienDbContext : DbContext
    {
        public QuanLySinhVienDbContext()
        {
        }

        public QuanLySinhVienDbContext(DbContextOptions<QuanLySinhVienDbContext> options)
            : base(options)
        {
        }

        public DbSet<Khoa> Khoas => Set<Khoa>();

        public DbSet<SinhVien> SinhViens => Set<SinhVien>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Đổi lại connection string cho đúng SQL Server / LocalDB / SQLite của bạn
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=QuanLySinhVienDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }


    }
}