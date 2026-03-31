using QLKS.Data.Entity.Nhom_ThanhToan;
using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Data.Enums;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_ThanhToan
{
    internal class ThanhToanService
    {
        QLKSContext context = new QLKSContext();

        // 🔥 Lấy hóa đơn
        public HoaDon LayHoaDon(int hoaDonId)
        {
            return context.HoaDons.FirstOrDefault(x => x.HoaDonId == hoaDonId);
        }

        // 🔥 Lấy danh sách hóa đơn chưa thanh toán
        public List<HoaDon> LayHoaDonChuaThanhToan()
        {
            return context.HoaDons
                .Where(x => x.TrangThai == TrangThaiHoaDon.ChuaThanhToan)
                .ToList();
        }
        public List<ThanhToan> LayTheoHoaDon(int hoaDonId)
        {
            return context.ThanhToans
                .Where(x => x.HoaDonId == hoaDonId)
                .OrderByDescending(x => x.ThoiGianThanhToan)
                .ToList();
        }

        // 🔥 Lấy lịch sử thanh toán (để show DataGrid)
        public List<object> LayLichSuThanhToan()
        {
            return context.ThanhToans
                .Select(x => new
                {
                    x.ThanhToanId,
                    x.HoaDonId,
                    x.SoTien,
                    x.ThoiGianThanhToan,
                    x.PhuongThuc,
                    x.GhiChu
                })
                .OrderByDescending(x => x.ThoiGianThanhToan)
                .ToList<object>();
        }

        // 🔥 Thanh toán
        public bool ThanhToan(int hoaDonId, decimal tienKhach, PhuongThucThanhToan pttt, string ghiChu)
        {
            var hd = context.HoaDons.FirstOrDefault(x => x.HoaDonId == hoaDonId);
            if (hd == null) return false;

            if (hd.TrangThai == TrangThaiHoaDon.DaThanhToan)
                throw new Exception("Hóa đơn đã thanh toán!");

            if (tienKhach < hd.ThanhTien)
                throw new Exception("Khách đưa chưa đủ tiền!");

            ThanhToan tt = new ThanhToan()
            {
                HoaDonId = hoaDonId,
                SoTien = hd.ThanhTien,
                ThoiGianThanhToan = DateTime.Now,
                PhuongThuc = PhuongThucThanhToan.TienMat,
                GhiChu = ghiChu
            };

            hd.TrangThai = TrangThaiHoaDon.DaThanhToan;

            context.ThanhToans.Add(tt);
            context.SaveChanges();

            return true;
        }
    }
}