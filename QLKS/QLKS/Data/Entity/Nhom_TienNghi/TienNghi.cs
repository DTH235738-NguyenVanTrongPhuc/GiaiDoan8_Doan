using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_TienNghi
{
    public class TienNghi
    {
        public int TienNghiId { get; set; }

        public string? TenTienNghi { get; set; }

        public string? MoTa { get; set; }

        // Navigation
        public virtual ICollection<PhongTienNghi> PhongTienNghis { get; set; } = new List<PhongTienNghi>();
    }
}
