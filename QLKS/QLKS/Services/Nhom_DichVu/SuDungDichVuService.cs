using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_DichVuKhachSuDung;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_DichVu
{
    internal class SuDungDichVuService
    {
        QLKSContext context = new QLKSContext();

        // Lấy danh sách tất cả dịch vụ
        public List<DichVu> LayDanhSachDichVu()
        {
            return context.DichVus.ToList();
        }

        // Thêm dịch vụ sử dụng cho 1 phòng
        public bool ThemDichVu(int nhanPhongId, int dichVuId, int soLuong)
        {
            var dv = context.DichVus.Find(dichVuId);
            if (dv == null) return false; // dịch vụ không tồn tại

            var sudung = new SuDungDichVu
            {
                NhanPhongId = nhanPhongId,
                DichVuId = dichVuId,
                SoLuong = soLuong,
                ThoiGianSuDung = DateTime.Now
            };

            context.SuDungDichVus.Add(sudung);
            context.SaveChanges();
            return true;
        }

        // Lấy danh sách dịch vụ theo phòng
        public List<SuDungDichVu> LayTheoNhanPhong(int nhanPhongId)
        {
            return context.SuDungDichVus
                .Include(x => x.DichVu) // QUAN TRỌNG: join với bảng DichVu để lấy thông tin giá
                .Where(x => x.NhanPhongId == nhanPhongId)
                .ToList();
        }

        // Xóa dịch vụ sử dụng
        public bool XoaDichVu(int id)
        {
            var dv = context.SuDungDichVus.Find(id);
            if (dv == null)
                return false;

            context.SuDungDichVus.Remove(dv);
            context.SaveChanges();
            return true;
        }

        // Tính tổng tiền dịch vụ cho 1 phòng
        public decimal TinhThanhTien(int nhanPhongId)
        {
            var danhSach = LayTheoNhanPhong(nhanPhongId);

            decimal tongTien = 0;
            foreach (var sd in danhSach)
            {
                if (sd.DichVu != null)
                    tongTien += sd.SoLuong * sd.DichVu.Gia;
            }

            return tongTien;
        }
    }
}