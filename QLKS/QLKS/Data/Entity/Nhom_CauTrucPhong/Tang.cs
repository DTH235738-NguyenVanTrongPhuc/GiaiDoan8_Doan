using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_CauTrucPhong
{
    public class Tang
    {
        public int TangId { get; set; }
        public string MaTang { get; set; }

        public string? TenTang { get; set; } 

        public int SoTang { get; set; }

        public string? GhiChu { get; set; }

       

        // Navigation
        public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>(); // Một tầng có thể có nhiều phòng
    }
}
