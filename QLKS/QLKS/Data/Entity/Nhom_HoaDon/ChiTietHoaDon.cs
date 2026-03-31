using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_HoaDon
{
    public class ChiTietHoaDon
    {
        public int ChiTietHoaDonId { get; set; }
        public int HoaDonId { get; set; }
        public string TenMuc { get; set; } = null!;
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
        // Navigation
        public virtual HoaDon HoaDon { get; set; } = null!;
    }
}
