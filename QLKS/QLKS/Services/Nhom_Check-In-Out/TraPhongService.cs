using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_Check_In_Out;
using QLKS.Data.Enums;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_Check_In_Out
{
    internal class TraPhongService
    {
        private readonly QLKSContext context = new QLKSContext();

        public List<TraPhong> LayDanhSachTraPhong()
        {
            return context.TraPhongs
                .Include(x => x.NhanPhong)
                    .ThenInclude(np => np.DatPhong)
                        .ThenInclude(dp => dp.KhachHang)
                .ToList();
        }

        public bool TraPhong(int nhanPhongId, string? ghiChu)
        {
            var np = context.NhanPhongs
                .Include(x => x.DatPhong)
                    .ThenInclude(dp => dp.ChiTietDatPhongs)
                .FirstOrDefault(x => x.NhanPhongId == nhanPhongId);

            if (np == null) return false;

            var dp = np.DatPhong;

            if (dp.TrangThai != TrangThaiDatPhong.DaNhanPhong)
                return false;

            if (context.TraPhongs.Any(x => x.NhanPhongId == nhanPhongId))
                return false;

            var traPhong = new TraPhong
            {
                NhanPhongId = nhanPhongId,
                KhachHangId = dp.KhachHangId,
                ThoiGianTra = DateTime.Now,
                GhiChu = ghiChu
            };

            context.TraPhongs.Add(traPhong);

            // ✅ Update trạng thái đặt phòng
            dp.TrangThai = TrangThaiDatPhong.DaTraPhong;

            // ✅ Update phòng
            foreach (var ct in dp.ChiTietDatPhongs)
            {
                var phong = context.Phongs.Find(ct.PhongId);
                if (phong != null)
                {
                    phong.TrangThai = TrangThaiPhong.Trong;
                }
            }

            context.SaveChanges();
            return true;
        }
    }
}   