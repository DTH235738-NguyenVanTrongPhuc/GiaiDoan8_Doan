using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.Entity.Nhom_NhanVien;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_LichSu
{
    public class LichSuPhong
    {
        public int LichSuPhongId { get; set; }

        public int PhongId { get; set; }

        public int? NhanVienId { get; set; }

        public DateTime ThoiGian { get; set; }

        public string HanhDong { get; set; } = null!;

        public string? GhiChu { get; set; }

        // Navigation
        public virtual Phong Phong { get; set; } = null!;

        public virtual NhanVien? NhanVien { get; set; }

    }
}
