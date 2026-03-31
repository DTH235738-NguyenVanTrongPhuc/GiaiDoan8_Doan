using QLKS.Data.Entity.Nhom_CauTrucPhong;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_TienNghi
{
    public class PhongTienNghi
    {
        public int PhongTienNghiId { get; set; }

        public int PhongId { get; set; }

        public int TienNghiId { get; set; }

        public int SoLuong { get; set; }

        // Navigation
        public virtual Phong Phong { get; set; } // Một phòng tiện nghi chỉ thuộc một phòng và một tiện nghi

        public virtual TienNghi TienNghi { get; set; } // Một phòng tiện nghi chỉ thuộc một phòng và một tiện nghi
    }
}
