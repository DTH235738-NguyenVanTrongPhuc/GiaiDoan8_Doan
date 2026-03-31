using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.Entity.Nhom_DichVuKhachSuDung;
using QLKS.Data.Entity.Nhom_HoaDon;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_Check_In_Out
{
    public class NhanPhong
    {
        public int NhanPhongId { get; set; }

        public int DatPhongId { get; set; }

        public DateTime ThoiGianNhan { get; set; }

        public string? GhiChu { get; set; }

        // Navigation
        public virtual DatPhong DatPhong { get; set; } = null!;

        public virtual ICollection<SuDungDichVu> SuDungDichVus { get; set; } = new List<SuDungDichVu>();

        public virtual HoaDon? HoaDon { get; set; }

        public virtual TraPhong? TraPhong { get; set; }
    }
}
