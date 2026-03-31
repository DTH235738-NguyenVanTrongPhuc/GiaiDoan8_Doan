using QLKS.Data.Entity.Nhom_KhachHang;
using QLKS.Services.Nhom_KhachHang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms.Nhom_DanhMuc
{
    public partial class frmLoaiKhachHang : Form
    {
        private LoaiKhachHangService service = new LoaiKhachHangService();
        public frmLoaiKhachHang()
        {
            InitializeComponent();
            dtgLoaiKhachHang.CellClick += dtgLoaiKhachHang_CellContentClick;
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            var ds = service.LayDanhSachLoaihKhachHang()
                .Select(x => new
                {
                    x.LoaiKhachId,
                    x.MaLoaiKhach,
                    x.TenLoaiKhach,
                    x.MucGiamGia,
                    x.MoTa
                }).ToList();

            dtgLoaiKhachHang.DataSource = ds;

            dtgLoaiKhachHang.Columns["LoaiKhachId"].Visible = false;
            dtgLoaiKhachHang.Columns["MaLoaiKhach"].HeaderText = "Mã";
            dtgLoaiKhachHang.Columns["TenLoaiKhach"].HeaderText = "Tên loại khách";
            dtgLoaiKhachHang.Columns["MucGiamGia"].HeaderText = "Giảm (%)";
            dtgLoaiKhachHang.Columns["MoTa"].HeaderText = "Mô tả";
        }
        private void frmLoaiKhachHang_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void dtgLoaiKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dtgLoaiKhachHang.Rows[e.RowIndex];

            txtMaLoaiKhach.Text = row.Cells["MaLoaiKhach"].Value?.ToString();
            txtTenLoaiKhach.Text = row.Cells["TenLoaiKhach"].Value?.ToString();
            txtGiamGia.Text = row.Cells["MucGiamGia"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();

            txtMaLoaiKhach.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaLoaiKhach.Text = service.TaoMaTuDong();
            txtTenLoaiKhach.Clear();
            txtGiamGia.Clear();
            txtMoTa.Clear();

            txtMaLoaiKhach.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTra()) return;

            LoaiKhach lk = new LoaiKhach()
            {
                MaLoaiKhach = txtMaLoaiKhach.Text,
                TenLoaiKhach = txtTenLoaiKhach.Text,
                MucGiamGia = string.IsNullOrEmpty(txtGiamGia.Text)
                                ? 0
                                : decimal.Parse(txtGiamGia.Text),
                MoTa = txtMoTa.Text
            };

            bool kq = service.ThemLoaiKhachHang(lk);

            if (kq)
            {
                MessageBox.Show("Thêm thành công!");
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show("Trùng mã loại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgLoaiKhachHang.CurrentRow == null)
            {
                MessageBox.Show("Chọn dữ liệu!");
                return;
            }

            int id = Convert.ToInt32(dtgLoaiKhachHang.CurrentRow.Cells["LoaiKhachId"].Value);

            LoaiKhach lk = new LoaiKhach()
            {
                LoaiKhachId = id,
                MaLoaiKhach = txtMaLoaiKhach.Text,
                TenLoaiKhach = txtTenLoaiKhach.Text,
                MucGiamGia = string.IsNullOrEmpty(txtGiamGia.Text)
                                ? 0
                                : decimal.Parse(txtGiamGia.Text),
                MoTa = txtMoTa.Text
            };

            bool kq = service.SuaLoaiKhachHang(lk);

            if (kq)
            {
                MessageBox.Show("Sửa thành công!");
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show("Lỗi sửa!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgLoaiKhachHang.CurrentRow == null)
            {
                MessageBox.Show("Chọn dữ liệu!");
                return;
            }

            int id = Convert.ToInt32(dtgLoaiKhachHang.CurrentRow.Cells["LoaiKhachId"].Value);

            if (MessageBox.Show("Xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bool kq = service.XoaLoaiKhachHang(id);

                if (kq)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSach();
                }
                else
                {
                    MessageBox.Show("Không thể xóa!");
                }
            }
        }
        private bool KiemTra()
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiKhach.Text))
            {
                MessageBox.Show("Nhập mã!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoaiKhach.Text))
            {
                MessageBox.Show("Nhập tên!");
                return false;
            }

            if (!string.IsNullOrEmpty(txtGiamGia.Text) && !decimal.TryParse(txtGiamGia.Text, out _))
            {
                MessageBox.Show("Giảm giá phải là số!");
                return false;
            }

            return true;
        }
    }
}
