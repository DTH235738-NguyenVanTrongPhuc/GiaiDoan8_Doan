using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_HoaDon
{
    public class ChiTietHoaDonService
    {
        private QLKSContext context = new QLKSContext();

        public List<ChiTietHoaDon> LayTheoHoaDon(int hoaDonId) =>
            context.ChiTietHoaDons.Where(x => x.HoaDonId == hoaDonId).ToList();

        public bool Them(ChiTietHoaDon ct)
        {
            ct.ThanhTien = ct.DonGia * ct.SoLuong;
            context.ChiTietHoaDons.Add(ct);
            context.SaveChanges();
            return true;
        }

        public bool Sua(ChiTietHoaDon ct)
        {
            var existing = context.ChiTietHoaDons.Find(ct.ChiTietHoaDonId);
            if (existing == null) return false;

            existing.TenMuc = ct.TenMuc;
            existing.DonGia = ct.DonGia;
            existing.SoLuong = ct.SoLuong;
            existing.ThanhTien = ct.DonGia * ct.SoLuong;

            context.SaveChanges();
            return true;
        }

        public bool Xoa(int chiTietId)
        {
            var ct = context.ChiTietHoaDons.Find(chiTietId);
            if (ct == null) return false;
            context.ChiTietHoaDons.Remove(ct);
            context.SaveChanges();
            return true;
        }

        public decimal TinhTongTien(int hoaDonId) =>
            LayTheoHoaDon(hoaDonId).Sum(x => x.ThanhTien);
    }
}