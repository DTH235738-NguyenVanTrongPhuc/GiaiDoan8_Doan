using QLKS.Data.Enums;
using QLKS.Services.Nhom_ThanhToan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms
{
    public partial class frmThanhToan : Form
    {
        private int? hoaDonId = null;
        private decimal thanhTien = 0;

        ThanhToanService service = new ThanhToanService();

        public frmThanhToan(int id)
        {
            InitializeComponent();
            hoaDonId = id;
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
            LoadLichSu();

            cboPTTT.DataSource = Enum.GetValues(typeof(PhuongThucThanhToan));

            txtThanhTien.ReadOnly = true;
            txtTienThua.ReadOnly = true;
        }
        private void LoadHoaDon()
        {
            var ds = service.LayHoaDonChuaThanhToan();

            cboHoaDon.DataSource = ds;
            cboHoaDon.DisplayMember = "HoaDonId";
            cboHoaDon.ValueMember = "HoaDonId";

            if (hoaDonId != null)
            {
                cboHoaDon.SelectedValue = hoaDonId;
                cboHoaDon.Enabled = false;
            }
        }

        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHoaDon.SelectedValue == null) return;

            int id = (int)cboHoaDon.SelectedValue;

            var hd = service.LayHoaDon(id);
            if (hd == null) return;

            thanhTien = hd.ThanhTien;

            txtThanhTien.Text = thanhTien.ToString("N0");
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboHoaDon.SelectedValue == null)
                {
                    MessageBox.Show("Chọn hóa đơn!");
                    return;
                }

                int id = (int)cboHoaDon.SelectedValue;

                if (!decimal.TryParse(txtTienKhach.Text, out decimal tienKhach))
                {
                    MessageBox.Show("Nhập tiền khách!");
                    return;
                }

                var pttt = (PhuongThucThanhToan)cboPTTT.SelectedItem;

                bool kq = service.ThanhToan(id, tienKhach, pttt, txtGhiChu.Text);

                if (kq)
                {
                    MessageBox.Show("Thanh toán thành công!");

                    LoadHoaDon();   // reload combobox
                    LoadLichSu();  // reload datagrid

                    txtTienKhach.Clear();
                    txtTienThua.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadLichSu()
        {
            if (cboHoaDon.SelectedValue == null) return;

            int hoaDonId = (int)cboHoaDon.SelectedValue;

            var ds = service.LayTheoHoaDon(hoaDonId)
                .Select(x => new
                {
                    x.ThanhToanId,
                    x.HoaDonId,
                    SoTien = x.SoTien.ToString("N0"),
                    ThoiGian = x.ThoiGianThanhToan.ToString("dd/MM/yyyy HH:mm"),
                    PhuongThuc = x.PhuongThuc,
                    x.GhiChu
                })
                .ToList();

            dtgThanhToan.DataSource = ds;
        }
    }
}
    

