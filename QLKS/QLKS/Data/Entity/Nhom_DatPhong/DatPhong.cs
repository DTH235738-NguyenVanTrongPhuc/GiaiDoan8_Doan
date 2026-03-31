using QLKS.Data.Entity.Nhom_KhachHang;
using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_DatPhong
{
    public class DatPhong
    {
        public int DatPhongId { get; set; }
        public string MaDatPhong { get; set; }

        public int KhachHangId { get; set; }

        public DateTime? NgayDat { get; set; }

        public DateTime? NgayNhanDuKien { get; set; }

        public DateTime? NgayTraDuKien { get; set; }

        public TrangThaiDatPhong TrangThai { get; set; }

        public string? GhiChu { get; set; }

        // Navigation
        public virtual KhachHang KhachHang { get; set; } = null!; // Một đặt phòng chỉ thuộc một khách hàng, nhưng một khách hàng có thể có nhiều đặt phòng

        public virtual ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>(); // Một đặt phòng có thể có nhiều chi tiết đặt phòng (nhiều phòng được đặt trong một lần đặt)
    }
}
