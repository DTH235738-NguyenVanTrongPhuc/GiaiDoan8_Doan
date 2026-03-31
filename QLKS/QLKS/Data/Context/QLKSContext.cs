using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.Entity.Nhom_Check_In_Out;
using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.Entity.Nhom_DichVuKhachSuDung;
using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Data.Entity.Nhom_KhachHang;
using QLKS.Data.Entity.Nhom_LichSu;
using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Data.Entity.Nhom_TaiKhoan;
using QLKS.Data.Entity.Nhom_TienNghi;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
namespace QLKS.Data.QLKS
{
    internal class QLKSContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
               "Server=LAPTOP-DN604OJP;Database=QLKS;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True");
        }
        // ===== Nhóm cấu trúc phòng =====
        public DbSet<Tang> Tangs { get; set; }
        public DbSet<LoaiPhong> LoaiPhongs { get; set; }
        public DbSet<Phong> Phongs { get; set; }

        // ===== Nhóm check in out =====
        public DbSet<NhanPhong> NhanPhongs { get; set; }
        public DbSet<TraPhong> TraPhongs { get; set; }

        // ===== Nhóm đặt phòng =====
        public DbSet<DatPhong> DatPhongs { get; set; }
        public DbSet<ChiTietDatPhong> ChiTietDatPhongs { get; set; }

        // ===== Nhóm dịch vụ =====
        public DbSet<DichVu> DichVus { get; set; }
        public DbSet<SuDungDichVu> SuDungDichVus { get; set; }

        // ===== Nhóm hóa đơn =====
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<KhuyenMai> KhuyenMais { get; set; }

        // ===== Nhóm khách hàng =====
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<LoaiKhach> LoaiKhachs { get; set; }

        // ===== Nhóm nhân viên =====
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<ChucVu> ChucVus { get; set; }

        // ===== Nhóm tài khoản =====
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<Role> Roles { get; set; }

        // ===== Nhóm tiện nghi =====
        public DbSet<TienNghi> TienNghis { get; set; }
        public DbSet<PhongTienNghi> PhongTienNghis { get; set; }

        // ===== Nhóm lịch sử =====
        public DbSet<LichSuPhong> LichSuPhongs { get; set; }
        public DbSet<LichSuHoaDon> LichSuHoaDons { get; set; }
        public DbSet<LichSuTaiKhoan> LichSuTaiKhoans { get; set; }
    }
}
