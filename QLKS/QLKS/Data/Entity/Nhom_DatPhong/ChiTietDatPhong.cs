using QLKS.Data.Entity.Nhom_CauTrucPhong;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_DatPhong
{
    public class ChiTietDatPhong
    {
        public int ChiTietDatPhongId { get; set; }

        public int DatPhongId { get; set; }

        public int PhongId { get; set; }

        public decimal GiaPhong { get; set; }
        public int SoNgay { get; set; } 

        public decimal ThanhTien { get; set; }

        // Navigation
        public virtual DatPhong DatPhong { get; set; } = null!; // Một chi tiết đặt phòng chỉ thuộc một đặt phòng và một phòng

        public virtual Phong Phong { get; set; } = null!; // Một chi tiết đặt phòng chỉ thuộc một đặt phòng và một phòng
    }
}
