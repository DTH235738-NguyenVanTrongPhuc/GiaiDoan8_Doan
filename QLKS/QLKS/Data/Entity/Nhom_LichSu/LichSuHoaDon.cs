using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Data.Entity.Nhom_NhanVien;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_LichSu
{
    public class LichSuHoaDon
    {
        public int LichSuHoaDonId { get; set; }
        public int HoaDonId { get; set; }
        public int? NhanVienId { get; set; }
        public DateTime ThoiGian { get; set; }
        public string HanhDong { get; set; } = null!;
        public string? GhiChu { get; set; }
        // Navigation
        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual NhanVien? NhanVien { get; set; }
    }
}
