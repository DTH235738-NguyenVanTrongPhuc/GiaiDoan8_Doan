using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_KhachHang
{
    public class KhachHang
    {
        public int KhachHangId { get; set; }
        public string? MaKH { get; set; }

        public string? HoTen { get; set; }

        public string? DienThoai { get; set; }

        public string? Email { get; set; }

        public string? DiaChi { get; set; }

        public string? CCCD { get; set; }

        public string? QuocTich { get; set; }

        public DateTime? NgaySinh { get; set; }

        public GioiTinh GioiTinh { get; set; }

        public int LoaiKhachId { get; set; }

        // Navigation
        public virtual LoaiKhach LoaiKhach { get; set; } = null!; // Một khách hàng chỉ thuộc một loại khách
    }
}
