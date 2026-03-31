using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_DatPhong
{
    public class DatPhongService
    {
        QLKSContext context = new QLKSContext();

        public List<DatPhong> LayDanhSachDatPhong()
        {
            return context.DatPhongs
              .Where(dp => dp.KhachHangId != null) // loại bỏ null
              .Include(dp => dp.KhachHang)
              .Include(dp => dp.ChiTietDatPhongs)
              .ThenInclude(ct => ct.Phong)
              .ToList();
        }

        public DatPhong LayDatPhongTheoID(int id)
        {
            return context.DatPhongs
                          .Include(dp => dp.KhachHang)
                          .Include(dp => dp.ChiTietDatPhongs)
                          .FirstOrDefault(dp => dp.DatPhongId == id);
        }

        public bool ThemDatPhong(DatPhong dp)
        {
            if (context.DatPhongs.Any(x => x.MaDatPhong == dp.MaDatPhong))
                return false; // trùng mã

            context.DatPhongs.Add(dp);
            context.SaveChanges();
            return true;
        }

        public bool SuaDatPhong(DatPhong dp)
        {
            var existing = context.DatPhongs.Find(dp.DatPhongId);
            if (existing == null) return false;

            if (context.DatPhongs.Any(x => x.MaDatPhong == dp.MaDatPhong && x.DatPhongId != dp.DatPhongId))
                return false;

            existing.MaDatPhong = dp.MaDatPhong;
            existing.KhachHangId = dp.KhachHangId;
            existing.NgayDat = dp.NgayDat;
            existing.NgayNhanDuKien = dp.NgayNhanDuKien;
            existing.NgayTraDuKien = dp.NgayTraDuKien;
            existing.TrangThai = dp.TrangThai;
            existing.GhiChu = dp.GhiChu;

            context.SaveChanges();
            return true;
        }

        public bool XoaDatPhong(int id)
        {
            var dp = context.DatPhongs.Find(id);
            if (dp == null) return false;

            context.DatPhongs.Remove(dp);
            context.SaveChanges();
            return true;
        }

        // Tạo mã tự động kiểu DP001, DP002
        public string TaoMaDatPhong()
        {
            var last = context.DatPhongs.OrderByDescending(x => x.DatPhongId).FirstOrDefault();
            int stt = (last != null) ? last.DatPhongId + 1 : 1;
            return "DP" + stt.ToString("D3");
        }
    }
}