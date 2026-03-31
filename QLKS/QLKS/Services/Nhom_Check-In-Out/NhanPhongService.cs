using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_Check_In_Out;
using QLKS.Data.Enums;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_Check_In_Out
{
    internal class NhanPhongService
    {
        private readonly QLKSContext context = new QLKSContext();

        // =========================
        // 1. Lấy danh sách
        // =========================
        public List<NhanPhong> LayDanhSachNhanPhong()
        {
            return context.NhanPhongs
                .Include(x => x.DatPhong)
                    .ThenInclude(dp => dp.KhachHang)
                .Include(x => x.TraPhong)
                .ToList();
        }

        // =========================
        // 2. Lấy theo ID
        // =========================
        public NhanPhong LayNhanPhongTheoID(int id)
        {
            return context.NhanPhongs
                .Include(x => x.DatPhong)
                    .ThenInclude(dp => dp.ChiTietDatPhongs)
                .FirstOrDefault(x => x.NhanPhongId == id);
        }

        // =========================
        // 3. NHẬN PHÒNG
        // =========================
        public bool NhanPhong(int datPhongId, string? ghiChu)
        {
            var dp = context.DatPhongs
                .Include(x => x.ChiTietDatPhongs)
                .FirstOrDefault(x => x.DatPhongId == datPhongId);

            if (dp == null)
                return false;

            // ❌ chưa xác nhận
            if (dp.TrangThai != TrangThaiDatPhong.DaXacNhan)
                return false;

            // ❌ đã nhận rồi
            if (dp.TrangThai == TrangThaiDatPhong.DaNhanPhong)
                return false;

            // ❌ đã tồn tại nhận phòng
            if (context.NhanPhongs.Any(x => x.DatPhongId == datPhongId))
                return false;

            // ✔ tạo nhận phòng
            var nhanPhong = new NhanPhong
            {
                DatPhongId = datPhongId,
                ThoiGianNhan = DateTime.Now,
                GhiChu = ghiChu
            };

            context.NhanPhongs.Add(nhanPhong);

            // ✔ update trạng thái đặt phòng
            dp.TrangThai = TrangThaiDatPhong.DaNhanPhong;

            // ✔ update trạng thái phòng
            foreach (var ct in dp.ChiTietDatPhongs)
            {
                var phong = context.Phongs.Find(ct.PhongId);
                if (phong != null)
                {
                    phong.TrangThai = TrangThaiPhong.DangO;
                }
            }

            context.SaveChanges();
            return true;
        }

        // =========================
        // 4. Sửa
        // =========================
        public bool SuaNhanPhong(int id, string? ghiChu)
        {
            var np = context.NhanPhongs.Find(id);
            if (np == null)
                return false;

            np.GhiChu = ghiChu;

            context.SaveChanges();
            return true;
        }

        // =========================
        // 5. Xóa (rollback trạng thái)
        // =========================
        public bool XoaNhanPhong(int id)
        {
            var np = context.NhanPhongs
                .Include(x => x.DatPhong)
                    .ThenInclude(dp => dp.ChiTietDatPhongs)
                .FirstOrDefault(x => x.NhanPhongId == id);

            if (np == null)
                return false;

            var dp = np.DatPhong;

            // ✔ rollback trạng thái đặt phòng
            dp.TrangThai = TrangThaiDatPhong.DaXacNhan;

            // ✔ rollback trạng thái phòng
            foreach (var ct in dp.ChiTietDatPhongs)
            {
                var phong = context.Phongs.Find(ct.PhongId);
                if (phong != null)
                {
                    phong.TrangThai = TrangThaiPhong.Trong;
                }
            }

            context.NhanPhongs.Remove(np);
            context.SaveChanges();
            return true;
        }
    }
}