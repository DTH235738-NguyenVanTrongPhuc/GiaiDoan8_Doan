using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_DatPhong
{
    public class ChiTietDatPhongService
    {
        QLKSContext context = new QLKSContext();

        // Lấy danh sách
        public List<ChiTietDatPhong> LayDanhSach()
        {
            return context.ChiTietDatPhongs.ToList();
        }

        // Thêm 1 dòng
        public bool Them(ChiTietDatPhong ct)
        {
            context.ChiTietDatPhongs.Add(ct);
            context.SaveChanges();
            return true;
        }

        // 🔥 Thêm nhiều dòng (QUAN TRỌNG NHẤT)
        public bool ThemDanhSach(List<ChiTietDatPhong> list, int datPhongId)
        {
            foreach (var item in list)
            {
                // tránh trùng phòng trong cùng đặt phòng
                bool exists = context.ChiTietDatPhongs
                    .Any(x => x.DatPhongId == datPhongId && x.PhongId == item.PhongId);

                if (exists) continue;

                item.DatPhongId = datPhongId;

                context.ChiTietDatPhongs.Add(item);
            }

            context.SaveChanges();
            return true;
        }

        // Sửa
        public bool Sua(ChiTietDatPhong ct)
        {
            var existing = context.ChiTietDatPhongs.Find(ct.ChiTietDatPhongId);
            if (existing == null) return false;

            existing.DatPhongId = ct.DatPhongId;
            existing.PhongId = ct.PhongId;
            existing.GiaPhong = ct.GiaPhong;
            existing.SoNgay = ct.SoNgay;
            existing.ThanhTien = ct.ThanhTien;

            context.SaveChanges();
            return true;
        }

        // Xóa
        public bool Xoa(int id)
        {
            var ct = context.ChiTietDatPhongs.Find(id);
            if (ct == null) return false;

            context.ChiTietDatPhongs.Remove(ct);
            context.SaveChanges();
            return true;
        }
    }
}