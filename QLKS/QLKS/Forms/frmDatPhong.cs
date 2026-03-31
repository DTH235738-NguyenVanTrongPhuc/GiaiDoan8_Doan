using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.Enums;
using QLKS.Data.QLKS;
using QLKS.Forms.Nhom_DanhMuc;
using QLKS.Services.Nhom_DatPhong;
using QLKS.Services.Nhom_KhachHang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms
{
    public partial class frmDatPhong : Form
    {
        public event Action OnDatPhongChanged;
        private DatPhongService datPhongService = new DatPhongService();
        private KhachHangService khachHangService = new KhachHangService();

        public frmDatPhong()
        {
            InitializeComponent();
            dtgDatPhong.CellClick += dtgDatPhong_CellContentClick;
        }



        private void frmDatPhong_Load(object sender, EventArgs e)
        {
            LoadDanhSachKhachHang();
            LoadTrangThai();
            LoadDanhSachDatPhong();
        }
        private void LoadDanhSachKhachHang()
        {
            var dsKH = khachHangService.LayDanhSachKhachHang();
            cboKhachHang.DataSource = dsKH;
            cboKhachHang.DisplayMember = "TenKhachHang";
            cboKhachHang.ValueMember = "KhachHangId";
        }
        private void LoadDanhSachDatPhong()
        {
            var ds = datPhongService.LayDanhSachDatPhong()
            .Select(dp => new
            {
                dp.DatPhongId,
                dp.MaDatPhong,
                KhachHangId = dp.KhachHangId,

                TenKhachHang = dp.KhachHang?.HoTen ?? "", // null safe
                MaPhong = dp.ChiTietDatPhongs
            .Select(ct => ct.Phong.SoPhong)
            .FirstOrDefault(),
                NgayDat = dp.NgayDat?.ToShortDateString() ?? "",
                NgayNhanDuKien = dp.NgayNhanDuKien?.ToShortDateString() ?? "",
                NgayTraDuKien = dp.NgayTraDuKien?.ToShortDateString() ?? "",
                TrangThai = HienThiTrangThai(dp.TrangThai),
                GhiChu = dp.GhiChu ?? ""
            })
            .ToList();

            dtgDatPhong.DataSource = ds;

            dtgDatPhong.Columns["DatPhongId"].HeaderText = "ID";
            dtgDatPhong.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
            dtgDatPhong.Columns["TenKhachHang"].HeaderText = "Khách hàng";
            dtgDatPhong.Columns["NgayDat"].HeaderText = "Ngày đặt";
            dtgDatPhong.Columns["NgayNhanDuKien"].HeaderText = "Ngày nhận dự kiến";
            dtgDatPhong.Columns["NgayTraDuKien"].HeaderText = "Ngày trả dự kiến";
            dtgDatPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
            dtgDatPhong.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void LoadTrangThai()
        {
            cbTrangThai.DataSource = Enum.GetValues(typeof(TrangThaiDatPhong))
                .Cast<TrangThaiDatPhong>()
                .Select(x => new
                {
                    Value = x,                // giá trị enum thực
                    Text = HienThiTrangThai(x) // text hiển thị
                })
                .ToList();

            cbTrangThai.DisplayMember = "Text";
            cbTrangThai.ValueMember = "Value";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaDatPhong.Clear();
            cboKhachHang.SelectedIndex = -1;

            txtGhiChu.Clear();
            dtNgayDat.Value = DateTime.Now;
            dtNgayNhan.Value = DateTime.Now;
            dtNgayTra.Value = DateTime.Now;

            txtMaDatPhong.Focus();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;


        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Chọn khách hàng!");
                return;
            }

            // Lấy trạng thái từ cbTrangThai
            if (cbTrangThai.SelectedValue == null)
            {
                MessageBox.Show("Chọn trạng thái!");
                return;
            }

            DatPhong dp = new DatPhong()
            {
                MaDatPhong = txtMaDatPhong.Text.Trim(),
                KhachHangId = Convert.ToInt32(cboKhachHang.SelectedValue),
                NgayDat = dtNgayDat.Value,
                NgayNhanDuKien = dtNgayNhan.Value,
                NgayTraDuKien = dtNgayTra.Value,
                TrangThai = (TrangThaiDatPhong)cbTrangThai.SelectedValue, // lấy enum đúng
                GhiChu = txtGhiChu.Text
            };

            if (datPhongService.ThemDatPhong(dp))
            {
                MessageBox.Show("Thêm đặt phòng thành công!");
                LoadDanhSachDatPhong();
                OnDatPhongChanged?.Invoke();
            }
            else
            {
                MessageBox.Show("Trùng mã đặt phòng!");
            }
        }


        private void dtgDatPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;

            var row = dtgDatPhong.Rows[e.RowIndex];

            txtMaDatPhong.Text = row.Cells["MaDatPhong"].Value?.ToString() ?? "";
            cboKhachHang.SelectedIndex = cboKhachHang.FindStringExact(row.Cells["TenKhachHang"].Value?.ToString() ?? "");

            DateTime ngayDat, ngayNhan, ngayTra;
            DateTime.TryParse(row.Cells["NgayDat"].Value?.ToString(), out ngayDat);
            DateTime.TryParse(row.Cells["NgayNhanDuKien"].Value?.ToString(), out ngayNhan);
            DateTime.TryParse(row.Cells["NgayTraDuKien"].Value?.ToString(), out ngayTra);

            dtNgayDat.Value = ngayDat != DateTime.MinValue ? ngayDat : DateTime.Now;
            dtNgayNhan.Value = ngayNhan != DateTime.MinValue ? ngayNhan : DateTime.Now;
            dtNgayTra.Value = ngayTra != DateTime.MinValue ? ngayTra : DateTime.Now;

            var tt = row.Cells["TrangThai"].Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(tt) &&
              Enum.TryParse<TrangThaiDatPhong>(tt, out var status))
            {
                cbTrangThai.SelectedValue = status;
            }

            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgDatPhong.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgDatPhong.CurrentRow.Cells["DatPhongId"].Value);

            if (datPhongService.XoaDatPhong(id))
            {
                MessageBox.Show("Xóa thành công!");
                LoadDanhSachDatPhong();
            }
            else
            {
                MessageBox.Show("Không xóa được!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgDatPhong.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgDatPhong.CurrentRow.Cells["DatPhongId"].Value);

            TrangThaiDatPhong tt;
            if (!Enum.TryParse<TrangThaiDatPhong>(cboKhachHang.Text.Trim(), out tt))
            {
                MessageBox.Show("Trạng thái không hợp lệ!");
                cboKhachHang.Focus();
                return;
            }

            DatPhong dp = new DatPhong()
            {
                DatPhongId = id, // chỉ khi sửa
                MaDatPhong = txtMaDatPhong.Text.Trim(),
                KhachHangId = Convert.ToInt32(cboKhachHang.SelectedValue),
                NgayDat = dtNgayDat.Value,
                NgayNhanDuKien = dtNgayNhan.Value,
                NgayTraDuKien = dtNgayTra.Value,
                TrangThai = (TrangThaiDatPhong)cbTrangThai.SelectedValue,
                GhiChu = txtGhiChu.Text
            };

            if (datPhongService.SuaDatPhong(dp))
            {
                MessageBox.Show("Sửa đặt phòng thành công!");
                LoadDanhSachDatPhong();
            }
            else
            {
                MessageBox.Show("Không tìm thấy đặt phòng!");
            }
        }

        private string HienThiTrangThai(TrangThaiDatPhong tt)
        {
            switch (tt)
            {
                case TrangThaiDatPhong.ChoXacNhan: return "Chờ xác nhận";
                case TrangThaiDatPhong.DaXacNhan: return "Đã xác nhận";
                case TrangThaiDatPhong.DaHuy: return "Đã hủy";
                case TrangThaiDatPhong.DaNhanPhong: return "Đã nhận phòng";
                case TrangThaiDatPhong.DaTraPhong: return "Đã trả phòng";
                default: return "";
            }

        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dtgDatPhong.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgDatPhong.CurrentRow.Cells["DatPhongId"].Value);
            string ma = dtgDatPhong.CurrentRow.Cells["MaDatPhong"].Value?.ToString();

            DateTime ngayNhan = DateTime.Parse(dtgDatPhong.CurrentRow.Cells["NgayNhanDuKien"].Value.ToString());
            DateTime ngayTra = DateTime.Parse(dtgDatPhong.CurrentRow.Cells["NgayTraDuKien"].Value.ToString());

            var form = new frmChiTietDatPhong(id, ma, ngayNhan, ngayTra);
            form.ShowDialog();
        }

        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            if (dtgDatPhong.CurrentRow == null) return;

            int datPhongId = Convert.ToInt32(
                dtgDatPhong.CurrentRow.Cells["DatPhongId"].Value
            );

            string maDP = dtgDatPhong.CurrentRow.Cells["MaDatPhong"].Value.ToString();

            frmNhanPhong f = new frmNhanPhong(datPhongId, maDP);

            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSachDatPhong(); // reload lại
            }
        }

        private void btnTraPhong_Click(object sender, EventArgs e)
        {
            if (dtgDatPhong.CurrentRow == null)
            {
                MessageBox.Show("Chọn dòng trước!");
                return;
            }

            var row = dtgDatPhong.CurrentRow;

            int datPhongId = Convert.ToInt32(row.Cells["DatPhongId"].Value);
            string maDatPhong = row.Cells["MaDatPhong"].Value?.ToString();
            string tenKH = row.Cells["TenKhachHang"].Value?.ToString();

            // ✅ THÊM DÒNG NÀY (LỖI CỦA BẠN Ở ĐÂY)
            string maPhong = row.Cells["MaPhong"].Value?.ToString();

            DateTime ngayDat = DateTime.Parse(row.Cells["NgayDat"].Value.ToString());
            DateTime ngayNhan = DateTime.Parse(row.Cells["NgayNhanDuKien"].Value.ToString());
            DateTime ngayTra = DateTime.Parse(row.Cells["NgayTraDuKien"].Value.ToString());

            frmTraPhong f = new frmTraPhong(
                datPhongId,
                maDatPhong,
                tenKH,
                maPhong, // ✅ giờ sẽ không lỗi
                ngayDat,
                ngayNhan,
                ngayTra
            );


            f.ShowDialog();
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSachDatPhong(); // ✅ QUAN TRỌNG
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // 🔄 Load lại danh sách
            dtgDatPhong.DataSource = null;   // 🔄 reset binding
            LoadDanhSachDatPhong();

            // 🔄 Reset form nhập
            txtMaDatPhong.Clear();
            cboKhachHang.SelectedIndex = -1;
            txtGhiChu.Clear();

            dtNgayDat.Value = DateTime.Now;
            dtNgayNhan.Value = DateTime.Now;
            dtNgayTra.Value = DateTime.Now;

            cbTrangThai.SelectedIndex = 0;

            // 🔄 enable lại nút
            btnSua.Enabled = true;
            btnXoa.Enabled = true;

            txtMaDatPhong.Focus();
        }
    }
}
