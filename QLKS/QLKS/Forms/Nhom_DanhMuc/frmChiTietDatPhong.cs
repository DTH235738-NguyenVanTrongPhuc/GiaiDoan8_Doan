    using Microsoft.EntityFrameworkCore;
    using QLKS.Data.Entity.Nhom_CauTrucPhong;
    using QLKS.Data.Entity.Nhom_DatPhong;
    using QLKS.Data.QLKS;
using QLKS.Services.Nhom_DatPhong;
using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Windows.Forms;
    
    namespace QLKS.Forms.Nhom_DanhMuc
    {
    public partial class frmChiTietDatPhong : Form
    {
        QLKSContext context = new QLKSContext();
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DatPhongId { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaDatPhong { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime NgayNhanDuKien { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime NgayTraDuKien { get; set; }

        private List<Phong> dsPhong = new List<Phong>();

        ChiTietDatPhongService service = new ChiTietDatPhongService();

        public List<ChiTietDatPhong> listChiTiet = new List<ChiTietDatPhong>();
        public frmChiTietDatPhong(int datPhongId, string maDatPhong, DateTime ngayNhan, DateTime ngayTra)
        {
            InitializeComponent();
            DatPhongId = datPhongId;
            MaDatPhong = maDatPhong;
            NgayNhanDuKien = ngayNhan;
            NgayTraDuKien = ngayTra;
            LoadChiTietTuDB();
        }

        private void frmChiTietDatPhong_Load(object sender, EventArgs e)
        {

            // hiển thị ngày (nếu có textbox)
            txtMaDP.Text = MaDatPhong;
            txtNgayNhan.Text = NgayNhanDuKien.ToShortDateString();
            txtNgayTra.Text = NgayTraDuKien.ToShortDateString();

            LoadPhong();
            LoadGrid();
            LoadChiTietTuDB();
        }
        private void LoadPhong()
         {
                dsPhong = context.Phongs
            .Include(p => p.LoaiPhong)
            .ToList();

            cbPhong.DataSource = dsPhong;
            cbPhong.DisplayMember = "SoPhong";   // hiển thị mã phòng
            cbPhong.ValueMember = "PhongId";
        }

        private void cbPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPhong.SelectedItem == null) return;

            // 👇 Lấy trực tiếp object Phong
            Phong p = cbPhong.SelectedItem as Phong;

            if (p == null || p.LoaiPhong == null) return;

            txtLoaiPhong.Text = p.LoaiPhong.TenLoaiPhong;
            txtGiaPhong.Text = p.LoaiPhong.GiaTheoNgay.ToString("N0");
        }

        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (listChiTiet.Count == 0)
            {
                MessageBox.Show("Chưa chọn phòng!");
                return;
            }

            service.ThemDanhSach(listChiTiet, DatPhongId);

            MessageBox.Show("Lưu chi tiết đặt phòng thành công!");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void TinhTongTien()
        {
            decimal tong = listChiTiet.Sum(x => x.ThanhTien);
            txtTongTien.Text = tong.ToString("N0");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgChiTiet.CurrentRow == null) return;

            int phongId = Convert.ToInt32(dtgChiTiet.CurrentRow.Cells["PhongId"].Value);

            var item = listChiTiet.FirstOrDefault(x => x.PhongId == phongId);

            if (item != null)
                listChiTiet.Remove(item);

            LoadGrid();
        }

        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            if (cbPhong.SelectedValue == null) return;

            int phongId = Convert.ToInt32(cbPhong.SelectedValue); // Lấy ID phòng từ combobox

            var p = dsPhong.FirstOrDefault(x => x.PhongId == phongId);

            if (p == null || p.LoaiPhong == null)
            {
                MessageBox.Show("Phòng hoặc loại phòng chưa có dữ liệu!");
                return;
            }

            // Check trùng phòng
            if (listChiTiet.Any(x => x.PhongId == phongId))
            {
                MessageBox.Show("Phòng đã được chọn!");
                return;
            }

            // Tính số ngày ở dựa vào ngày nhận – trả
            int soNgay = (NgayTraDuKien.Date - NgayNhanDuKien.Date).Days;
            if (soNgay <= 0) soNgay = 1;

            decimal gia = p.LoaiPhong.GiaTheoNgay;

            // Thêm vào danh sách chi tiết
            listChiTiet.Add(new ChiTietDatPhong
            {
                DatPhongId = DatPhongId,
                PhongId = phongId,
                GiaPhong = gia,
                SoNgay = soNgay,
                ThanhTien = soNgay * gia
            });

            LoadGrid(); // Cập nhật DataGridView
        }

        private void groupBox2_Click(object sender, EventArgs e)
        {

        }
        private void LoadChiTietTuDB()
        {
            listChiTiet = context.ChiTietDatPhongs
                .Where(x => x.DatPhongId == DatPhongId)
                .ToList();
        }
        private void LoadGrid()
        {
            dtgChiTiet.DataSource = null;

            dtgChiTiet.DataSource = listChiTiet.Select(x =>
            {
                var phong = context.Phongs
                    .Include(p => p.LoaiPhong)
                    .FirstOrDefault(p => p.PhongId == x.PhongId);

                return new  
                {
                    x.PhongId,
                    MaDatPhong = MaDatPhong, // 👈 thêm
                    LoaiPhong = phong?.LoaiPhong?.TenLoaiPhong ?? "",
                    x.SoNgay,
                    Gia = x.GiaPhong,
                    x.ThanhTien
                };
            }).ToList();

            // đặt tên cột cho đẹp
            dtgChiTiet.Columns["MaDatPhong"].HeaderText = "Mã ĐP";
            dtgChiTiet.Columns["LoaiPhong"].HeaderText = "Loại phòng";
            dtgChiTiet.Columns["SoNgay"].HeaderText = "Số ngày";
            dtgChiTiet.Columns["Gia"].HeaderText = "Giá";
            dtgChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";

            TinhTongTien();
        }
    }
}
