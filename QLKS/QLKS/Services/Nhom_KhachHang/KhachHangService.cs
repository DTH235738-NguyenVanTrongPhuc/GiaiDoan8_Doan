using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_KhachHang;
using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Text;

namespace QLKS.Services.Nhom_KhachHang
{
    internal class KhachHangService
    {
        QLKSContext context = new QLKSContext();

        // Lấy danh sách khach hang
        public List<KhachHang> LayDanhSachKhachHang()
        {
            return context.KhachHangs
                 .Include(kh => kh.LoaiKhach) // bắt buộc load loại khách
                 .ToList();
        }

        // Lấy khach hang theo ID
        public KhachHang LayKhachHangTheoID(int id)
        {
            return context.KhachHangs.Find(id);
        }

        // Thêm khach hang
        public bool ThemKhachHang(KhachHang khachhang)
        {
            if (context.KhachHangs.Any(k => k.MaKH == khachhang.MaKH))
                return false;

            context.KhachHangs.Add(khachhang);
            context.SaveChanges();
            return true;
        }

        // Sửa khach hang
        public bool SuaKhachHang(KhachHang khachhang)
        {
            var existing = context.KhachHangs.Find(khachhang.KhachHangId);

            if (existing == null)
                return false;

            existing.LoaiKhachId = khachhang.LoaiKhachId;
            existing.KhachHangId = khachhang.KhachHangId;
            existing.HoTen = khachhang.HoTen;
            existing.DiaChi = khachhang.DiaChi;
            existing.DienThoai = khachhang.DienThoai;
            existing.Email = khachhang.Email;
            existing.CCCD = khachhang.CCCD;
            existing.QuocTich = khachhang.QuocTich;
            existing.GioiTinh = khachhang.GioiTinh;
            context.SaveChanges();
            return true;
        }

        // Xóa khach hang
        public bool XoaKhachHang(int id)
        {
            var khachhang = context.KhachHangs.Find(id);

            if (khachhang == null)
                return false;

            context.KhachHangs.Remove(khachhang);
            context.SaveChanges();
            return true;
        }
    }
}
