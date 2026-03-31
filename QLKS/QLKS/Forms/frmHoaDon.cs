using QLKS.Data.Entity.Nhom_HoaDon;
using QLKS.Forms.Nhom_DanhMuc;
using QLKS.Services.Nhom_HoaDon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms
{
    public partial class frmHoaDon : Form
    {
        private HoaDonService hdService = new HoaDonService();
        private KhuyenMaiService kmService = new KhuyenMaiService();

       

        private int NhanPhongId;
        private decimal tongTienPhong;
        private decimal tienGiam;
        private decimal thanhTien;
        public frmHoaDon()
        {
            InitializeComponent();
            txtMaNhanPhong.ReadOnly = true; // TextBox chỉ hiển thị ID phòng
            LoadHoaDon();
            LoadKhuyenMai();
        }
        public void GanPhong(int nhanPhongId)
        {
            NhanPhongId = nhanPhongId;
            txtMaNhanPhong.Text = nhanPhongId.ToString();
        }
        private void LoadHoaDon()
        {
            dtgHoaDon.DataSource = null;
            dtgHoaDon.DataSource = hdService.LayTatCa();

            // Ẩn cột không cần thiết
            dtgHoaDon.Columns["ChiTietHoaDons"].Visible = false;
            dtgHoaDon.Columns["NhanPhong"].Visible = false;
            dtgHoaDon.Columns["KhuyenMai"].Visible = false;
        }
        public void SetTienPhong(decimal tong, decimal giam, decimal thanh)
        {
            tongTienPhong = tong;
            tienGiam = giam;
            thanhTien = thanh;

            txtTong.Text = tongTienPhong.ToString("N0");
            txtTienGiam.Text = tienGiam.ToString("N0");
            txtThanhTien.Text = thanhTien.ToString("N0");
        }
        private void LoadKhuyenMai()
        {
            var kmList = kmService.LayTatCa();
            cbKM.DataSource = kmList;
            cbKM.DisplayMember = "TenKhuyenMai";
            cbKM.ValueMember = "KhuyenMaiId";

            cbKM.SelectedIndexChanged += cbKM_SelectedIndexChanged;
        }

        public void SetData(int nhanPhongId, decimal tongTien, int? khuyenMaiId)
        {
            NhanPhongId = nhanPhongId;
            tongTienPhong = tongTien;

            txtMaNhanPhong.Text = nhanPhongId.ToString();
            txtTong.Text = tongTien.ToString("N0");

            if (khuyenMaiId != null)
            {
                cbKM.SelectedValue = khuyenMaiId;

                var km = cbKM.SelectedItem as KhuyenMai;

                if (km != null)
                {
                    tienGiam = tongTienPhong * km.PhanTramGiam / 100;
                    thanhTien = tongTienPhong - tienGiam;
                }
            }
            else
            {
                tienGiam = 0;
                thanhTien = tongTienPhong;
            }

            txtTienGiam.Text = tienGiam.ToString("N0");
            txtThanhTien.Text = thanhTien.ToString("N0");
        }
        private void frmHoaDon_Load(object sender, EventArgs e)
        {

        }

        private void dtgHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            

        }

        private void btnchitiethoadon_Click(object sender, EventArgs e)
        {
           
        }

        private void cbKM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKM.SelectedItem == null) return;

            var km = cbKM.SelectedItem as KhuyenMai;

            tienGiam = km != null ? tongTienPhong * km.PhanTramGiam / 100 : 0;
            thanhTien = tongTienPhong - tienGiam;

            txtTienGiam.Text = tienGiam.ToString("N0");
            txtThanhTien.Text = thanhTien.ToString("N0");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (NhanPhongId == 0)
            {
                MessageBox.Show("Chưa chọn phòng!");
                return;
            }

            var hd = new HoaDon
            {
                NhanPhongId = NhanPhongId,
                KhuyenMaiId = cbKM.SelectedValue != null ? (int?)cbKM.SelectedValue : null,
                TongTien = tongTienPhong,
                TienGiam = tienGiam,
                ThanhTien = thanhTien,
                NgayLap = DateTime.Now,
                TrangThai = QLKS.Data.Enums.TrangThaiHoaDon.DaThanhToan,
                GhiChu = txtGhiChu.Text
            };

            hdService.Them(hd);

            LoadHoaDon();
            MessageBox.Show("Thêm hóa đơn thành công!");
        }
    }
}
