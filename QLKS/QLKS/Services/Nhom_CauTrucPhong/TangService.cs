using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.QLKS;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QLKS.Services.Nhom_CauTrucPhong
{
    public class TangService
    {
        QLKSContext context = new QLKSContext();
        public List<Tang> LayDanhSachTang()
        {
            return context.Tangs.ToList();
        }
        public Tang LayTangTheoID(int id)
        {
            return context.Tangs.Find(id);
        }

        // Thêm tầng mới
        public bool ThemTang(Tang tang)
        {
           // kiểm tra trùng mã hoặc tên
            if (context.Tangs.Any(t => t.MaTang == tang.MaTang || t.TenTang == tang.TenTang))
                return false;

            context.Tangs.Add(tang);
            context.SaveChanges();
            return true;
        }

        // Cập nhật tầng
        public bool SuaTang(Tang tang)
        {
            var existing = context.Tangs.Find(tang.TangId);

            if (existing == null)
                return false;
            // kiểm tra trùng mã (trừ chính nó)
            if (context.Tangs.Any(t => t.MaTang == tang.MaTang && t.TangId != tang.TangId))
                return false;
            existing.TenTang = tang.TenTang;
            existing.MaTang = tang.MaTang;
            existing.SoTang = tang.SoTang;
            existing.GhiChu = tang.GhiChu;


            context.SaveChanges();
            return true;
        }

        // Xóa tầng
        public bool XoaTang(int id)
        {
            var tang = context.Tangs.Find(id);

            if (tang == null)
                return false;

            // kiểm tra tầng còn phòng không
            if (context.Phongs.Any(p => p.TangId == id))
                return false;

            context.Tangs.Remove(tang);
            context.SaveChanges();
            return true;
        }

    }
}