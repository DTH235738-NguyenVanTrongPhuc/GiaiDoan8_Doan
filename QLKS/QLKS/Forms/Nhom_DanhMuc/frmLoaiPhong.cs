using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Services.Nhom_CauTrucPhong;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms.Nhom_DanhMuc
{
    public partial class frmLoaiPhong : Form
    {
        private LoaiPhongService loaiPhongService = new LoaiPhongService();
        public frmLoaiPhong()
        {
            InitializeComponent();
            dtgLoaiPhong.CellClick += dtgLoaiPhong_CellContentClick;

        }

        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            LoadDanhSachLoaiPhong();
        }
        private void LoadDanhSachLoaiPhong()
        {
            var ds = loaiPhongService.LayDanhSachLoaiPhong()
                .Select(lp => new
                {
                    lp.LoaiPhongId,
                    lp.MaLoaiPhong,
                    lp.TenLoaiPhong,
                    lp.GiaTheoGio,
                    lp.GiaTheoNgay,
                    lp.SoNguoiToiDa,
                    lp.GhiChu
                }).ToList();

            dtgLoaiPhong.AutoGenerateColumns = true;
            dtgLoaiPhong.DataSource = ds;

            // Đổi tên cột
            dtgLoaiPhong.Columns["LoaiPhongId"].Visible = false;
            dtgLoaiPhong.Columns["MaLoaiPhong"].HeaderText = "Mã";
            dtgLoaiPhong.Columns["TenLoaiPhong"].HeaderText = "Tên loại";
            dtgLoaiPhong.Columns["GiaTheoGio"].HeaderText = "Giá giờ";
            dtgLoaiPhong.Columns["GiaTheoNgay"].HeaderText = "Giá ngày";
            dtgLoaiPhong.Columns["SoNguoiToiDa"].HeaderText = "Số người";
            dtgLoaiPhong.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtGiaTheoNgay.Clear();
            txtGiaTheoGio.Clear();
            txtSoNguoi.Clear();
            txtGhiChu.Clear();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void dtgLoaiPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dtgLoaiPhong.Rows[e.RowIndex];

            txtMaLoai.Text = row.Cells["MaLoaiPhong"].Value?.ToString();
            txtTenLoai.Text = row.Cells["TenLoaiPhong"].Value?.ToString();
            txtGiaTheoGio.Text = row.Cells["GiaTheoGio"].Value?.ToString();
            txtGiaTheoNgay.Text = row.Cells["GiaTheoNgay"].Value?.ToString();
            txtSoNguoi.Text = row.Cells["SoNguoiToiDa"].Value?.ToString();
            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgLoaiPhong.CurrentRow == null)
            {
                MessageBox.Show("Chọn loại phòng cần xóa!");
                return;
            }

            int id = Convert.ToInt32(dtgLoaiPhong.CurrentRow.Cells["LoaiPhongId"].Value);

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (rs == DialogResult.Yes)
            {
                bool kq = loaiPhongService.XoaLoaiPhong(id);

                if (kq)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSachLoaiPhong();
                }
                else
                {
                    MessageBox.Show("Không thể xóa (đang có phòng)!");
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTra()) return;

            LoaiPhong lp = new LoaiPhong()
            {
                MaLoaiPhong = txtMaLoai.Text,
                TenLoaiPhong = txtTenLoai.Text,
                GiaTheoGio = decimal.Parse(txtGiaTheoGio.Text),
                GiaTheoNgay = decimal.Parse(txtGiaTheoNgay.Text),
                SoNguoiToiDa = int.Parse(txtSoNguoi.Text),
                GhiChu = txtGhiChu.Text
            };

            bool kq = loaiPhongService.ThemLoaiPhong(lp);

            if (kq)
            {
                MessageBox.Show("Thêm thành công!");
                LoadDanhSachLoaiPhong();
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            else
            {
                MessageBox.Show("Mã loại phòng đã tồn tại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgLoaiPhong.CurrentRow == null)
            {
                MessageBox.Show("Chọn loại phòng cần sửa!");
                return;
            }

            int id = Convert.ToInt32(dtgLoaiPhong.CurrentRow.Cells["LoaiPhongId"].Value);

            LoaiPhong lp = new LoaiPhong()
            {
                LoaiPhongId = id,
                MaLoaiPhong = txtMaLoai.Text,
                TenLoaiPhong = txtTenLoai.Text,
                GiaTheoGio = decimal.Parse(txtGiaTheoGio.Text),
                GiaTheoNgay = decimal.Parse(txtGiaTheoGio.Text),
                SoNguoiToiDa = int.Parse(txtSoNguoi.Text),
                GhiChu = txtGhiChu.Text
            };

            bool kq = loaiPhongService.SuaLoaiPhong(lp);

            if (kq)
            {
                MessageBox.Show("Sửa thành công!");
                LoadDanhSachLoaiPhong();
            }
            else
            {
                MessageBox.Show("Trùng mã hoặc lỗi!");
            }
        }
        private bool KiemTra()
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
            {
                MessageBox.Show("Nhập mã loại!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Nhập tên loại!");
                return false;
            }

            if (!decimal.TryParse(txtGiaTheoGio.Text, out _))
            {
                MessageBox.Show("Giá giờ phải là số!");
                return false;
            }

            if (!decimal.TryParse(txtGiaTheoNgay.Text, out _))
            {
                MessageBox.Show("Giá ngày phải là số!");
                return false;
            }

            if (!int.TryParse(txtSoNguoi.Text, out _))
            {
                MessageBox.Show("Số người phải là số!");
                return false;
            }

            return true;
        }
    }
}
