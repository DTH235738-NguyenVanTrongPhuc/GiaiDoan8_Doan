using QLKS.Data.Entity.Nhom_KhachHang;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_KhachHang
{
    public class LoaiKhachHangService
    {
        QLKSContext context = new QLKSContext();

        // 🔹 Lấy danh sách
        public List<LoaiKhach> LayDanhSachLoaihKhachHang()
        {
            return context.LoaiKhachs.ToList();
        }

        // 🔹 Lấy theo ID
        public LoaiKhach LayLoaiKhachTheoID(int id)
        {
            return context.LoaiKhachs.Find(id);
        }

        // 🔹 Thêm
        public bool ThemLoaiKhachHang(LoaiKhach lk)
        {
            // ❗ kiểm tra trùng MÃ (quan trọng)
            if (context.LoaiKhachs.Any(x => x.MaLoaiKhach == lk.MaLoaiKhach))
                return false;

            context.LoaiKhachs.Add(lk);
            context.SaveChanges();
            return true;
        }

        // 🔹 Sửa
        public bool SuaLoaiKhachHang(LoaiKhach lk)
        {
            var existing = context.LoaiKhachs.Find(lk.LoaiKhachId);

            if (existing == null)
                return false;

            // ❗ kiểm tra trùng mã (trừ chính nó)
            if (context.LoaiKhachs.Any(x => x.MaLoaiKhach == lk.MaLoaiKhach
                                        && x.LoaiKhachId != lk.LoaiKhachId))
                return false;

            existing.MaLoaiKhach = lk.MaLoaiKhach;
            existing.TenLoaiKhach = lk.TenLoaiKhach;
            existing.MoTa = lk.MoTa;
            existing.MucGiamGia = lk.MucGiamGia;

            context.SaveChanges();
            return true;
        }

        // 🔹 Xóa
        public bool XoaLoaiKhachHang(int id)
        {
            var lk = context.LoaiKhachs.Find(id);

            if (lk == null)
                return false;

            // ❗ kiểm tra khóa ngoại
            if (context.KhachHangs.Any(k => k.LoaiKhachId == id))
                return false;

            context.LoaiKhachs.Remove(lk);
            context.SaveChanges();
            return true;
        }

        // 🔹 Tạo mã tự động LK001
        public string TaoMaTuDong()
        {
            int count = context.LoaiKhachs.Count() + 1;
            return "LK" + count.ToString("D3");
        }
    }
}