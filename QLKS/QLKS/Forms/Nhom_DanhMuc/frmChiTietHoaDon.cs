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
    public partial class frmChiTietHoaDon : Form
    {
        private ChiTietHoaDonService Service = new ChiTietHoaDonService();
        private int _hoaDonId;
        public frmChiTietHoaDon(int hoaDonId)
        {
            InitializeComponent();
            _hoaDonId = hoaDonId;
            LoadChiTiet();
        }

        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {

        }
        private void LoadChiTiet()
        {
            dtgChiTietHoaDon.DataSource = null;
            dtgChiTietHoaDon.DataSource = Service.LayTheoHoaDon(_hoaDonId)
                .Select(x => new
                {
                    x.ChiTietHoaDonId,
                    x.TenMuc,
                    x.DonGia,
                    x.SoLuong,
                    x.ThanhTien
                }).ToList();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txttenMuc.Text))
            {
                MessageBox.Show("Vui lòng nhập tên dịch vụ/mục.");
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia))
            {
                MessageBox.Show("Giá phải là số hợp lệ.");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng phải là số hợp lệ.");
                return;
            }

            // Tạo object ChiTietHoaDon
            var ct = new ChiTietHoaDon
            {
                HoaDonId = _hoaDonId,
                TenMuc = txttenMuc.Text,
                DonGia = donGia,
                SoLuong = soLuong
            };

            Service.Them(ct);
            LoadChiTiet();
            ClearInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgChiTietHoaDon.CurrentRow == null) return;

            int id = (int)dtgChiTietHoaDon.CurrentRow.Cells["ChiTietHoaDonId"].Value;
            Service.Xoa(id);
            LoadChiTiet();
        }
        private void ClearInput()
        {
            txttenMuc.Text = "";
            txtDonGia.Text = "";
            txtSoLuong.Text = "";
        }
    }
}
