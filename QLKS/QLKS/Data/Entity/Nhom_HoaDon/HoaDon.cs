using QLKS.Data.Entity.Nhom_Check_In_Out;
using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_HoaDon
{
    public class HoaDon
    {
        public int HoaDonId { get; set; }
        public int NhanPhongId { get; set; }
        public int? KhuyenMaiId { get; set; }
        public decimal TongTien { get; set; }
        public decimal TienGiam { get; set; }
        public decimal ThanhTien { get; set; }
        public DateTime NgayLap { get; set; }
        public TrangThaiHoaDon TrangThai { get; set; }
        public string? GhiChu { get; set; }
        // Navigation
        public virtual NhanPhong NhanPhong { get; set; } = null!;
        public virtual KhuyenMai? KhuyenMai { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}
