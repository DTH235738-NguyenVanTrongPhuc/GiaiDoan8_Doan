using QLKS.Data.Entity.Nhom_DichVuKhachSuDung;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_DichVu
{
    internal class DichVuService
    {
        QLKSContext context = new QLKSContext();

        // =========================
        // Lấy danh sách
        // =========================
        public List<DichVu> LayDanhSach()
        {
            return context.DichVus.ToList();
        }

        // =========================
        // Thêm
        // =========================
        public bool Them(DichVu dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDichVu))
                return false;

            context.DichVus.Add(dv);
            context.SaveChanges();
            return true;
        }

        // =========================
        // Sửa
        // =========================
        public bool Sua(DichVu dv)
        {
            var existing = context.DichVus.Find(dv.DichVuId);
            if (existing == null)
                return false;

            existing.TenDichVu = dv.TenDichVu;
            existing.Gia = dv.Gia;
            existing.MoTa = dv.MoTa;

            context.SaveChanges();
            return true;
        }

        // =========================
        // Xóa
        // =========================
        public bool Xoa(int id)
        {
            var dv = context.DichVus.Find(id);
            if (dv == null)
                return false;

            context.DichVus.Remove(dv);
            context.SaveChanges();
            return true;
        }
    }
}