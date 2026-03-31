using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Data.QLKS;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_NhanVien
{
    public class NhanVienService
    {
        QLKSContext context = new QLKSContext();
       

        public List<NhanVien> LayDanhSachNhanVien()
        {
            return context.NhanViens
                   .Include(nv => nv.ChucVu) // load navigation property
                   .ToList();
        }

        public NhanVien LayNhanVienTheoID(int id)
        {
            return context.NhanViens.Find(id);
        }

        public bool ThemNhanVien(NhanVien nhanvien)
        {
            if (context.NhanViens.Any(x => x.MaNV == nhanvien.MaNV))
                return false;


            context.NhanViens.Add(nhanvien);
            context.SaveChanges();
            return true;
        }

        public bool SuaNhanVien(NhanVien nhanvien)
        {
            var existing = context.NhanViens.Find(nhanvien.NhanVienId);

            if (existing == null)
                return false;

            existing.MaNV = nhanvien.MaNV;
            existing.TenNhanVien = nhanvien.TenNhanVien;
            existing.NgaySinh = nhanvien.NgaySinh;
            existing.SoDienThoai = nhanvien.SoDienThoai;
            existing.DiaChi = nhanvien.DiaChi;
            existing.NgayVaoLam = nhanvien.NgayVaoLam;
            existing.TrangThai = nhanvien.TrangThai;
            existing.ChucVuId = nhanvien.ChucVuId;

            context.SaveChanges();
            return true;
        }

        public bool XoaNhanVien(int id)
        {
            var nhanvien = context.NhanViens.Find(id);

            if (nhanvien == null)
                return false;

            context.NhanViens.Remove(nhanvien);
            context.SaveChanges();
            return true;
        }
    }
}