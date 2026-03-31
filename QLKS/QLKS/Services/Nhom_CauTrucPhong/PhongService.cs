using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.Enums;
using QLKS.Data.QLKS;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_CauTrucPhong
{
    public class PhongService
    {
        QLKSContext context = new QLKSContext();

        // Lấy danh sách phòng
        public List<Phong> LayDanhSachPhong()
        {
            return context.Phongs
                .Include(p => p.Tang)
                .Include(p => p.LoaiPhong)
                .ToList();
        }
        // Lấy phòng theo ID
        public Phong LayPhongTheoID(int id)
        {
            return context.Phongs.Find(id);
        }
        public List<Phong> TimPhong(int? tangId, int? loaiPhongId, TrangThaiPhong? trangThai)
        {
            var query = context.Phongs.AsQueryable();

            if (tangId != null)
                query = query.Where(p => p.TangId == tangId);

            if (loaiPhongId != null)
                query = query.Where(p => p.LoaiPhongId == loaiPhongId);

            if (trangThai != null)
                query = query.Where(p => p.TrangThai == trangThai);

            return query.ToList();
        }
        // Thêm phòng
        public bool ThemPhong(Phong phong)
        {
            if (context.Phongs.Any(p => p.SoPhong == phong.SoPhong))
                return false;

            context.Phongs.Add(phong);
            context.SaveChanges();
            return true;
        }
        // Sửa phòng
        public bool SuaPhong(Phong phong)
        {
            var existing = context.Phongs.Find(phong.PhongId);

            if (existing == null)
                return false;
            if (phong.TrangThai != TrangThaiPhong.Trong)
                return false;
            existing.SoPhong = phong.SoPhong;
            existing.TangId = phong.TangId;
            existing.LoaiPhongId = phong.LoaiPhongId;
            existing.TrangThai = phong.TrangThai;

            context.SaveChanges();
            return true;
        }
        // Xóa phòng
        public bool XoaPhong(int id)
        {
            var phong = context.Phongs.Find(id);

            if (phong == null)
                return false;
            if (phong.TrangThai != TrangThaiPhong.Trong)
                return false;
            context.Phongs.Remove(phong);
            context.SaveChanges();
            return true;
        }
    }
}