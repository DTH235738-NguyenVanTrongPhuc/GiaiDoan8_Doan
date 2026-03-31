using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_KhachHang
{
    public class LoaiKhach
    {
        public int LoaiKhachId { get; set; }
        public string MaLoaiKhach { get; set; } = null!;

        public string? TenLoaiKhach { get; set; }

        public decimal MucGiamGia { get; set; }

        public string? MoTa { get; set; }

        // Navigation
        public virtual ICollection<KhachHang> KhachHangs { get; set; } = new List<KhachHang>(); // Một loại khách có thể có nhiều khách hàng
    }
}
