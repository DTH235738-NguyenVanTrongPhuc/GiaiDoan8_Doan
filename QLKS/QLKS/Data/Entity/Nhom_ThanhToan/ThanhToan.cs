using QLKS.Data.Entity.Nhom_HoaDon;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_ThanhToan
{
    public class ThanhToan
    {
        public int ThanhToanId { get; set; }

        public int HoaDonId { get; set; }

        public decimal SoTien { get; set; }

        public DateTime ThoiGianThanhToan { get; set; }

        public string? PhuongThuc { get; set; }

        public string? GhiChu { get; set; }

        // Navigation
        public virtual HoaDon HoaDon { get; set; } = null!;
    }
}
