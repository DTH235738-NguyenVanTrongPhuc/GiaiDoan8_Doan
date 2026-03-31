using QLKS.Data.Entity.Nhom_DichVuKhachSuDung;
using QLKS.Services.Nhom_DichVu;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms.Nhom_DanhMuc
{
    public partial class frmSuDungDichVu : Form
    {
        private int nhanPhongId; // Id của phòng hiện tại
        private SuDungDichVuService service = new SuDungDichVuService();
        public frmSuDungDichVu()
        {
            InitializeComponent();
            this.nhanPhongId = nhanPhongId;
            LoadDichVu();
            LoadDanhSach();
        }
        private void LoadDichVu()
        {
            var danhSach = service.LayDanhSachDichVu();
            cboDichVu.DataSource = danhSach;
            cboDichVu.DisplayMember = "TenDichVu"; // Hiển thị tên
            cboDichVu.ValueMember = "DichVuId";     // Giá trị là Id
        }
        private void LoadDanhSach()
        {
            var ds = service.LayTheoNhanPhong(nhanPhongId);
            dtgSuDungDV.DataSource = ds;
            dtgSuDungDV.Columns["DichVuId"].Visible = false;
            dtgSuDungDV.Columns["NhanPhongId"].Visible = false;

            // Thêm cột tạm tính tiền
            if (!dtgSuDungDV.Columns.Contains("ThanhTien"))
            {
                dtgSuDungDV.Columns.Add("ThanhTien", "Thành tiền");
            }

            foreach (DataGridViewRow row in dtgSuDungDV.Rows)
            {
                var sd = row.DataBoundItem as SuDungDichVu;
                if (sd != null && sd.DichVu != null)
                    row.Cells["ThanhTien"].Value = sd.SoLuong * sd.DichVu.Gia;
            }

            // Hiển thị tổng tiền
            lblThanhTien.Text = "Tổng tiền: " + service.TinhThanhTien(nhanPhongId).ToString("C0");
        }
        private void frmSuDungDichVu_Load(object sender, EventArgs e)
        {


        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedItem == null) return;

            int dichVuId = (int)cboDichVu.SelectedValue;
            int soLuong = (int)nudSoLuong.Value;

            service.ThemDichVu(nhanPhongId, dichVuId, soLuong);

            LoadDanhSach(); // Load lại danh sách sau khi thêm
        }
    }
    
}
