using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_HoaDon
{
    public class KhuyenMai
    {
        public int KhuyenMaiId { get; set; }
        public string TenKhuyenMai { get; set; } = null!;
        public decimal PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string? MoTa { get; set; }
        // Navigation
        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}
