using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.QLKS;
using QLKS.Forms.Nhom_DanhMuc;
using QLKS.Services.Nhom_Check_In_Out;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms
{
    public partial class frmNhanPhong : Form
    {
        public int SelectedNhanPhongId { get; private set; }

        int DatPhongId;
        string MaDatPhong;

        QLKSContext context = new QLKSContext();
        NhanPhongService service = new NhanPhongService();


        public frmNhanPhong(int datPhongId, string? maDP)
        {
            InitializeComponent();
            DatPhongId = datPhongId;
            MaDatPhong = maDP;
        }

        private void frmNhanPhong_Load(object sender, EventArgs e)
        {
            txtMaDatPhong.Text = MaDatPhong;

            LoadThongTin();
            LoadDanhSachPhong();
        }

        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            bool result = service.NhanPhong(DatPhongId, txtGhiChu.Text);

            if (!result)
            {
                MessageBox.Show("Không thể nhận phòng!");
                return;
            }

            MessageBox.Show("Nhận phòng thành công!");

            var np = context.NhanPhongs.FirstOrDefault(x => x.DatPhongId == DatPhongId);
            if (np == null)
            {
                MessageBox.Show("Không tìm thấy Nhận Phòng!");
                return;
            }

            SelectedNhanPhongId = np.NhanPhongId;

            HienThongTinNhanPhong();
        }
        private void LoadThongTin()
        {
            var dp = context.DatPhongs
                .Include(x => x.KhachHang)
                .FirstOrDefault(x => x.DatPhongId == DatPhongId);

            if (dp == null) return;

            txtkhachHang.Text = dp.KhachHang?.HoTen;
            txtNgayNhan.Text = dp.NgayNhanDuKien?.ToShortDateString();
            txtNgayTra.Text = dp.NgayTraDuKien?.ToShortDateString();
        }
        private void LoadDanhSachPhong()
        {
            var ds = context.ChiTietDatPhongs
                .Include(x => x.Phong)
                .ThenInclude(p => p.LoaiPhong)
                .Where(x => x.DatPhongId == DatPhongId)
                .ToList();

            dtgnhanphong.DataSource = ds.Select(x => new
            {
                SoPhong = x.Phong.SoPhong,
                LoaiPhong = x.Phong.LoaiPhong.TenLoaiPhong,
                Gia = x.GiaPhong,
                x.SoNgay,
                x.ThanhTien
            }).ToList();
        }

        private void HienThongTinNhanPhong()
        {
            var np = context.NhanPhongs
                .Include(x => x.DatPhong)
                .ThenInclude(d => d.KhachHang)
                .FirstOrDefault(x => x.DatPhongId == DatPhongId);

            if (np == null) return;

            dtgThongTinNhan.DataSource = new[]
            {
                new
                {
                    MaNhanPhong = np.NhanPhongId,
                    TenKhachHang = np.DatPhong.KhachHang?.HoTen,
                    NgayNhan = np.DatPhong.NgayNhanDuKien?.ToString("dd/MM/yyyy"),
                    NgayTra = np.DatPhong.NgayTraDuKien?.ToString("dd/MM/yyyy"),
                    NgayNhanThucTe = np.ThoiGianNhan.ToString("dd/MM/yyyy HH:mm")
                }
            };
        }
        private decimal TinhTongTienPhong()
        {
            decimal tong = 0;

            foreach (DataGridViewRow row in dtgnhanphong.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["ThanhTien"].Value != null)
                {
                    tong += Convert.ToDecimal(row.Cells["ThanhTien"].Value);
                }
            }

            return tong;
        }
        private void groupBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            if (SelectedNhanPhongId == 0)
            {
                MessageBox.Show("Chưa nhận phòng!");
                return;
            }

            decimal tongTien = TinhTongTienPhong();

            frmHoaDon f = new frmHoaDon();
            f.GanPhong(SelectedNhanPhongId, tongTien);
            f.ShowDialog();
        }

        private void btnSuDungDichVu_Click(object sender, EventArgs e)
        {
            if (SelectedNhanPhongId == 0)
            {
                MessageBox.Show("Chưa nhận phòng!");
                return;
            }

            frmSuDungDichVu f = new frmSuDungDichVu(SelectedNhanPhongId);
            f.ShowDialog();
        }
    }
}
