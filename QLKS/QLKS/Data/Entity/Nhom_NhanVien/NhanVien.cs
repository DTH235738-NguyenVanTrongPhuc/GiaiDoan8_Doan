using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using QLKS.Data.Entity.Nhom_TaiKhoan;
using QLKS.Data.Entity.Nhom_LichSu;
namespace QLKS.Data.Entity.Nhom_NhanVien
{
    public class NhanVien
    {
        public int NhanVienId { get; set; }
        public string? MaNV { get; set; }
        public string TenNhanVien { get; set; } = null!;
        public GioiTinh GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }
        public string SoDienThoai { get; set; } = null!;
        public string? DiaChi { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public int ChucVuId { get; set; }
        public bool TrangThai { get; set; }
        // Navigation
        public virtual ChucVu ChucVu { get; set; } = null!;
        public virtual TaiKhoan? TaiKhoan { get; set; }
        public virtual ICollection<LichSuPhong> LichSuPhongs { get; set; } = new List<LichSuPhong>();
    }
}
