using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_NhanVien
{
    public class ChucVuService
    {
        QLKSContext context = new QLKSContext();

        // Lấy danh sách
        public List<ChucVu> LayDanhSachChucVu()
        {
            return context.ChucVus.ToList();
        }

        // Thêm
        public bool ThemChucVu(ChucVu cv)
        {
            if (context.ChucVus.Any(x => x.MaChucVu == cv.MaChucVu))
                return false;

            context.ChucVus.Add(cv);
            context.SaveChanges();
            return true;
        }

        // Sửa
        public bool SuaChucVu(ChucVu cv)
        {
            var existing = context.ChucVus.Find(cv.ChucVuId);

            if (existing == null)
                return false;

            existing.MaChucVu = cv.MaChucVu;
            existing.TenChucVu = cv.TenChucVu;
            existing.MoTa = cv.MoTa;

            context.SaveChanges();
            return true;
        }

        // Xóa
        public bool XoaChucVu(int id)
        {
            var cv = context.ChucVus.Find(id);

            if (cv == null)
                return false;

            // kiểm tra có nhân viên không
            if (context.NhanViens.Any(nv => nv.ChucVuId == id))
                return false;

            context.ChucVus.Remove(cv);
            context.SaveChanges();
            return true;
        }
    }
}