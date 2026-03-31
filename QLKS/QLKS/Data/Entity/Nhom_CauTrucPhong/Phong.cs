using QLKS.Data.Entity.Nhom_TienNghi;
using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_CauTrucPhong
{
    public class Phong
    {
        public int PhongId { get; set; }
        public string? SoPhong { get; set; }
        public int LoaiPhongId { get; set; }
        public int TangId { get; set; }
        public TrangThaiPhong TrangThai { get; set; }
        public string? GhiChu { get; set; }
        // Navigation
        public virtual LoaiPhong LoaiPhong { get; set; } = null!; // Một phòng chỉ thuộc một loại phòng, nhưng một loại phòng có thể có nhiều phòng
        public virtual Tang Tang { get; set; } = null!;
        public virtual ICollection<PhongTienNghi> PhongTienNghis { get; set; } = new List<PhongTienNghi>();
    }
}
