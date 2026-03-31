using QLKS.Data.Entity.Nhom_KhachHang;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_Check_In_Out
{
    public class TraPhong
    {
        public int TraPhongId { get; set; }

        public int KhachHangId {  get; set; }

        public int NhanPhongId { get; set; }

        public DateTime ThoiGianTra { get; set; }

        public string? GhiChu { get; set; }

        // Navigation
        public virtual NhanPhong NhanPhong { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set;} = null!;
    }
}
