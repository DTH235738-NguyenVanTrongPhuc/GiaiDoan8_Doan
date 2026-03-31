using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Services.Nhom_HoaDon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms.Nhom_DanhMuc
{
    public partial class frmKhuyenMai : Form
    {
        private KhuyenMaiService kmService = new KhuyenMaiService();
        private int selectedId = 0;
        public frmKhuyenMai()
        {
            InitializeComponent();
            LoadKhuyenMai();
        }
        private void LoadKhuyenMai()
        {
            dtgKhuyenMai.DataSource = null;
            dtgKhuyenMai.DataSource = kmService.LayTatCa();
            dtgKhuyenMai.Columns["HoaDons"].Visible = false;
        }
        private void frmKhuyenMai_Load(object sender, EventArgs e)
        {

        }

        private void dtgKhuyenMai_SelectionChanged(object sender, EventArgs e)
        {
            if (dtgKhuyenMai.CurrentRow != null)
            {
                var km = (KhuyenMai)dtgKhuyenMai.CurrentRow.DataBoundItem;
                selectedId = km.KhuyenMaiId;
                txtTenKM.Text = km.TenKhuyenMai;
                numPhanTram.Value = km.PhanTramGiam;
                dtNgayBatDau.Value = km.NgayBatDau;
                dtNgayKetThuc.Value = km.NgayKetThuc;
                txtMoTa.Text = km.MoTa;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var km = new KhuyenMai
            {
                TenKhuyenMai = txtTenKM.Text,
                PhanTramGiam = numPhanTram.Value,
                NgayBatDau = dtNgayBatDau.Value,
                NgayKetThuc = dtNgayKetThuc.Value,
                MoTa = txtMoTa.Text
            };

            kmService.Them(km);
            LoadKhuyenMai();
            MessageBox.Show("Thêm khuyến mãi thành công!");
        }

        private void groupBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            var km = new KhuyenMai
            {
                KhuyenMaiId = selectedId,
                TenKhuyenMai = txtTenKM.Text,
                PhanTramGiam = numPhanTram.Value,
                NgayBatDau = dtNgayBatDau.Value,
                NgayKetThuc = dtNgayKetThuc.Value,
                MoTa = txtMoTa.Text
            };

            kmService.Sua(km);
            LoadKhuyenMai();
            MessageBox.Show("Cập nhật khuyến mãi thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa khuyến mãi này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                kmService.Xoa(selectedId);
                LoadKhuyenMai();
                MessageBox.Show("Xóa khuyến mãi thành công!");
            }
        }
    }
}
