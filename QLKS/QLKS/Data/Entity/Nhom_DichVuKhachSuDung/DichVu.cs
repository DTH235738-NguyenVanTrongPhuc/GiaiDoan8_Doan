using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_DichVuKhachSuDung
{
    public class DichVu
    {
        public int DichVuId { get; set; }

        public string TenDichVu { get; set; } = null!;

        public decimal Gia { get; set; }

        public string? MoTa { get; set; }

        // Navigation
        public virtual ICollection<SuDungDichVu> SuDungDichVus { get; set; } = new List<SuDungDichVu>();
    }
}
