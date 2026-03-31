using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_HoaDon
{
    public class KhuyenMaiService
    {
        private QLKSContext context = new QLKSContext();

        public List<KhuyenMai> LayTatCa() => context.KhuyenMais.ToList();

        public KhuyenMai LayTheoId(int id) => context.KhuyenMais.Find(id);

        public bool Them(KhuyenMai km)
        {
            context.KhuyenMais.Add(km);
            context.SaveChanges();
            return true;
        }

        public bool Sua(KhuyenMai km)
        {
            var existing = context.KhuyenMais.Find(km.KhuyenMaiId);
            if (existing == null) return false;

            existing.TenKhuyenMai = km.TenKhuyenMai;
            existing.PhanTramGiam = km.PhanTramGiam;
            existing.NgayBatDau = km.NgayBatDau;
            existing.NgayKetThuc = km.NgayKetThuc;
            existing.MoTa = km.MoTa;

            context.SaveChanges();
            return true;
        }

        public bool Xoa(int id)
        {
            var km = context.KhuyenMais.Find(id);
            if (km == null) return false;
            context.KhuyenMais.Remove(km);
            context.SaveChanges();
            return true;
        }
    }
}