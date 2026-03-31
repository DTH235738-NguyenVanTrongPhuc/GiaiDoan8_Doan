using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Data.Entity.Nhom_TaiKhoan;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_LichSu
{
    public class LichSuTaiKhoan
    {
        public int LichSuTaiKhoanId { get; set; }
        public int TaiKhoanId { get; set; }
        public int? NhanVienId { get; set; }
        public DateTime ThoiGian { get; set; }
        public string HanhDong { get; set; } = null!;
        public string? GhiChu { get; set; }
        // Navigation
        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
        public virtual NhanVien? NhanVien { get; set; }
    }
}
