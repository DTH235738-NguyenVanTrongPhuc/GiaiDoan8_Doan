using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Services.Nhom_NhanVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms.Nhom_DanhMuc
{
    public partial class frmChucVu : Form
    {
        private ChucVuService chucVuService = new ChucVuService();
        public frmChucVu()
        {
            InitializeComponent();
            dtgChucvu.CellClick += dtgChucvu_CellContentClick;
        }

        private void frmChucVu_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            var ds = chucVuService.LayDanhSachChucVu()
                .Select(x => new
                {
                    x.ChucVuId,
                    x.MaChucVu,
                    x.TenChucVu,
                    x.MoTa
                }).ToList();

            dtgChucvu.DataSource = ds;

            dtgChucvu.Columns["ChucVuId"].HeaderText = "ID";
            dtgChucvu.Columns["MaChucVu"].HeaderText = "Mã CV";
            dtgChucvu.Columns["TenChucVu"].HeaderText = "Tên Chức Vụ";
            dtgChucvu.Columns["Mota"].HeaderText = "Mô tả";
        }

        private void dtgChucvu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dtgChucvu.Rows[e.RowIndex];

            txtMaChuVu.Text = row.Cells["MaChucVu"].Value?.ToString();
            txtTenChucVu.Text = row.Cells["TenChucVu"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaChuVu.Clear();
            txtTenChucVu.Clear();
            txtMoTa.Clear();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTra()) return;

            ChucVu cv = new ChucVu()
            {
                MaChucVu = txtMaChuVu.Text,
                TenChucVu = txtTenChucVu.Text,
                MoTa = txtMoTa.Text
            };

            if (chucVuService.ThemChucVu(cv))
            {
                MessageBox.Show("Thêm thành công!");
                LoadDanhSach();
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            else
            {
                MessageBox.Show("Trùng mã chức vụ!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgChucvu.CurrentRow == null)
            {
                MessageBox.Show("Chọn dòng!");
                return;
            }

            int id = Convert.ToInt32(dtgChucvu.CurrentRow.Cells["ChucVuId"].Value);

            ChucVu cv = new ChucVu()
            {
                ChucVuId = id,
                MaChucVu = txtMaChuVu.Text,
                TenChucVu = txtTenChucVu.Text,
                MoTa = txtMoTa.Text
            };

            if (chucVuService.SuaChucVu(cv))
            {
                MessageBox.Show("Sửa thành công!");
                LoadDanhSach();
            }
            else
            {
                MessageBox.Show("Không tìm thấy!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgChucvu.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgChucvu.CurrentRow.Cells["ChucVuId"].Value);

            if (MessageBox.Show("Xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (chucVuService.XoaChucVu(id))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSach();
                }
                else
                {
                    MessageBox.Show("Không thể xóa (đang có nhân viên)!");
                }
            }
        }
        private bool KiemTra()
        {
            if (string.IsNullOrWhiteSpace(txtMaChuVu.Text))
            {
                MessageBox.Show("Nhập mã!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenChucVu.Text))
            {
                MessageBox.Show("Nhập tên!");
                return false;
            }

            return true;
        }
    }
}
