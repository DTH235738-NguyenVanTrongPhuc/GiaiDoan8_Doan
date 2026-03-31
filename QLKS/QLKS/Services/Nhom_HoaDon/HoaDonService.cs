using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Data.Entity.Nhom_Check_In_Out;
using QLKS.Data.QLKS;
using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace QLKS.Services.Nhom_HoaDon
{
    public class HoaDonService
    {
        private QLKSContext context = new QLKSContext();

        // Lấy tất cả hóa đơn
        public List<HoaDon> LayTatCa()
        {
            return context.HoaDons
                .Include(h => h.NhanPhong)
                .Include(h => h.KhuyenMai)
                .Include(h => h.ChiTietHoaDons)
                .ToList();
        }

        // Lấy hóa đơn theo ID
        public HoaDon LayTheoId(int id)
        {
            return context.HoaDons
                .Include(h => h.NhanPhong)
                .Include(h => h.KhuyenMai)
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefault(h => h.HoaDonId == id);
        }

        // Thêm hóa đơn mới
        public bool Them(HoaDon hd)
        {
            // Kiểm tra phòng nhận có tồn tại không
            var np = context.NhanPhongs.Find(hd.NhanPhongId);
            if (np == null) throw new Exception("Phòng nhận không tồn tại!");

            // Nếu có mã khuyến mãi, kiểm tra tồn tại
            if (hd.KhuyenMaiId != null)
            {
                var km = context.KhuyenMais.Find(hd.KhuyenMaiId);
                if (km == null) throw new Exception("Khuyến mãi không tồn tại!");
            }

            // Tính toán tổng tiền, tiền giảm, thanh tiền nếu chưa có
            if (hd.TongTien == 0 && hd.ChiTietHoaDons.Any())
                hd.TongTien = hd.ChiTietHoaDons.Sum(x => x.ThanhTien);

            if (hd.KhuyenMai != null)
                hd.TienGiam = hd.TongTien * hd.KhuyenMai.PhanTramGiam / 100;
            else
                hd.TienGiam = 0;

            hd.ThanhTien = hd.TongTien - hd.TienGiam;

            // Ngày lập
            if (hd.NgayLap == default) hd.NgayLap = DateTime.Now;

            // Trạng thái mặc định nếu chưa gán
            hd.TrangThai = hd.TrangThai;

            context.HoaDons.Add(hd);
            context.SaveChanges();
            return true;
        }

        // Cập nhật hóa đơn
        public bool Sua(HoaDon hd)
        {
            var existing = context.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .Include(h => h.KhuyenMai)
                .FirstOrDefault(h => h.HoaDonId == hd.HoaDonId);

            if (existing == null) return false;

            existing.NhanPhongId = hd.NhanPhongId;
            existing.KhuyenMaiId = hd.KhuyenMaiId;

            // Cập nhật lại tổng tiền, tiền giảm, thanh tiền
            existing.TongTien = hd.ChiTietHoaDons?.Sum(x => x.ThanhTien) ?? hd.TongTien;

            if (existing.KhuyenMai != null)
                existing.TienGiam = existing.TongTien * existing.KhuyenMai.PhanTramGiam / 100;
            else
                existing.TienGiam = 0;

            existing.ThanhTien = existing.TongTien - existing.TienGiam;

            existing.NgayLap = hd.NgayLap;
            existing.TrangThai = hd.TrangThai;
            existing.GhiChu = hd.GhiChu;

            context.SaveChanges();
            return true;
        }

        // Xóa hóa đơn
        public bool Xoa(int id)
        {
            var hd = context.HoaDons.Find(id);
            if (hd == null) return false;

            context.HoaDons.Remove(hd);
            context.SaveChanges();
            return true;
        }
    }
}