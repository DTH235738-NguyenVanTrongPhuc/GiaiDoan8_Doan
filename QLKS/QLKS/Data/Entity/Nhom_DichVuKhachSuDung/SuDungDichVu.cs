using QLKS.Data.Entity.Nhom_Check_In_Out;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_DichVuKhachSuDung
{
    public class SuDungDichVu
    {
        public int SuDungDichVuId { get; set; }

        public int NhanPhongId { get; set; }

        public int DichVuId { get; set; }

        public int SoLuong { get; set; }

        public DateTime ThoiGianSuDung { get; set; }

        // Navigation
        public virtual NhanPhong NhanPhong { get; set; } = null!;

        public virtual DichVu DichVu { get; set; } = null!;
    }
}
