using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Data.Entity.Nhom_TaiKhoan
{
    public class Role
    {
        public int RoleId { get; set; }

        public string TenRole { get; set; } = null!;

        public string? MoTa { get; set; }

        // Navigation
        public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
    }
}
