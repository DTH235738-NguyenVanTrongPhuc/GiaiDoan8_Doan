using Guna.UI2.WinForms;
using QLKS.Data.Entity.Nhom_DichVuKhachSuDung;
using QLKS.Services.Nhom_DichVu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms
{
    public partial class frmDichVu : Form
    {
        DichVuService service = new DichVuService();
        public frmDichVu()
        {
            InitializeComponent();

        }

        private void frmDichVu_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }
        private void LoadGrid()
        {
            var ds = service.LayDanhSach()
                .Select(x => new
                {
                    x.DichVuId,
                    x.TenDichVu,
                    x.Gia,
                    x.MoTa
                })
                .ToList();

            dtgDichVu.DataSource = ds;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DichVu dv = new DichVu()
            {
                TenDichVu = txtTenDV.Text,
                Gia = decimal.Parse(txtGiaDV.Text),
                MoTa = txtMoTa.Text
            };

            if (service.Them(dv))
            {
                MessageBox.Show("Thêm thành công!");
                LoadGrid();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgDichVu.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgDichVu.CurrentRow.Cells["DichVuId"].Value);

            DichVu dv = new DichVu()
            {
                DichVuId = id,
                TenDichVu = txtTenDV.Text,
                Gia = decimal.Parse(txtGiaDV.Text),
                MoTa = txtMoTa.Text
            };

            if (service.Sua(dv))
            {
                MessageBox.Show("Sửa thành công!");
                LoadGrid();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgDichVu.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgDichVu.CurrentRow.Cells["DichVuId"].Value);

            if (service.Xoa(id))
            {
                MessageBox.Show("Xóa thành công!");
                LoadGrid();
            }
        }
    }
}
