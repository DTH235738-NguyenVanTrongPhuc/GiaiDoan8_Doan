using QLKS.Data.Entity.Nhom_NhanVien;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_TaiKhoan
{
    public class TaiKhoan
    {
        public int TaiKhoanId { get; set; }

        public string TenDangNhap { get; set; } = null!;
        public string MatKhau { get; set; } = null!;
        public int NhanVienId { get; set; }
        public int RoleId { get; set; }
        public bool TrangThai { get; set; }
        // Navigation
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;
    }
}
