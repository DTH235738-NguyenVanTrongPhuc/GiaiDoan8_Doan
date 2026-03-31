using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_CauTrucPhong
{
    public class LoaiPhong
    {
        public int LoaiPhongId { get; set; }
        public string MaLoaiPhong { get; set; } = null!;

        public string? TenLoaiPhong { get; set; }

        public decimal GiaTheoGio { get; set; }   
        public decimal GiaTheoNgay { get; set; }

        public int SoNguoiToiDa { get; set; }

        public string? GhiChu { get; set; }

        // Navigation
        public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>(); // Một loại phòng có thể có nhiều phòng
    }
}
