using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_NhanVien
{
    public class ChucVu
    {
        public int ChucVuId { get; set; }
        public string MaChucVu { get; set; } = null!;
        public string TenChucVu { get; set; } = null!;
        public string? MoTa { get; set; }
        // Navigation
        public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
    }
}
