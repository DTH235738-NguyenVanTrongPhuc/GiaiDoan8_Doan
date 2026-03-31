using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_CauTrucPhong
{
    public class LoaiPhongService
    {
        QLKSContext context = new QLKSContext();

        // Lấy danh sách loại phòng
        public List<LoaiPhong> LayDanhSachLoaiPhong()
        {
            return context.LoaiPhongs.ToList();
        }

        // Lấy loại phòng theo ID
        public LoaiPhong LayLoaiPhongTheoID(int id)
        {
            return context.LoaiPhongs.Find(id);
        }

        // Thêm loại phòng
        public bool ThemLoaiPhong(LoaiPhong loaiPhong)
        {
            if (context.LoaiPhongs.Any(x => x.MaLoaiPhong == loaiPhong.MaLoaiPhong))
                return false;

            context.LoaiPhongs.Add(loaiPhong);
            context.SaveChanges();
            return true;
        }

        // Sửa loại phòng
        public bool SuaLoaiPhong(LoaiPhong loaiPhong)
        {
            var existing = context.LoaiPhongs.Find(loaiPhong.LoaiPhongId);
            if (existing == null) return false;

            // ❗ check trùng mã (trừ chính nó)
            if (context.LoaiPhongs.Any(x =>
                x.MaLoaiPhong == loaiPhong.MaLoaiPhong &&
                x.LoaiPhongId != loaiPhong.LoaiPhongId))
                return false;

            // ❗ check trùng tên (optional)
            if (context.LoaiPhongs.Any(x =>
                x.TenLoaiPhong == loaiPhong.TenLoaiPhong &&
                x.LoaiPhongId != loaiPhong.LoaiPhongId))
                return false;

            existing.MaLoaiPhong = loaiPhong.MaLoaiPhong;
            existing.TenLoaiPhong = loaiPhong.TenLoaiPhong;
            existing.GiaTheoGio = loaiPhong.GiaTheoGio;
            existing.GiaTheoNgay = loaiPhong.GiaTheoNgay;
            existing.SoNguoiToiDa = loaiPhong.SoNguoiToiDa;
            existing.GhiChu = loaiPhong.GhiChu ?? "";

            context.SaveChanges();
            return true;
        }

        // Xóa loại phòng
        public bool XoaLoaiPhong(int id)
        {
            var lp = context.LoaiPhongs.Find(id);
            if (lp == null) return false;

            // ❗ có phòng thì không cho xóa
            if (context.Phongs.Any(p => p.LoaiPhongId == id))
                return false;

            context.LoaiPhongs.Remove(lp);
            context.SaveChanges();
            return true;
        }
    }
}