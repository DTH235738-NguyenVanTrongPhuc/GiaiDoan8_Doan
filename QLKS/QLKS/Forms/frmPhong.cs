using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Data.Entity.Nhom_DatPhong;
using QLKS.Data.Enums;
using QLKS.Services.Nhom_CauTrucPhong;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms
{
    public partial class frmPhong : Form
    {
        public event Action OnPhongChanged;
        private PhongService phongService = new PhongService();
        private TangService tangService = new TangService();
        private LoaiPhongService loaiPhongService = new LoaiPhongService();
        public frmPhong()
        {
            InitializeComponent();
        }

        private void frmPhong_Load(object sender, EventArgs e)
        {
            LoadTrangThai();
            LoadTang();
            LoadLoaiPhong();
            LoadDanhSachPhong();
            dtgPhong.BorderStyle = BorderStyle.None;
            dtgPhong.EnableHeadersVisualStyles = false;

            dtgPhong.BorderStyle = BorderStyle.None;
            dtgPhong.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dtgPhong.BackgroundColor = Color.White;
            dtgPhong.EnableHeadersVisualStyles = false;

            // Header
            dtgPhong.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dtgPhong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(74, 108, 247);
            dtgPhong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dtgPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgPhong.ColumnHeadersHeight = 40;

            // Rows
            dtgPhong.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgPhong.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 220, 255);
            dtgPhong.DefaultCellStyle.SelectionForeColor = Color.Black;

            dtgPhong.RowTemplate.Height = 35;
            dtgPhong.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // Remove row header (cột trống bên trái)
            dtgPhong.RowHeadersVisible = false;

            // Auto fill
            dtgPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
        private void LoadTrangThai()
        {
            cbTrangThai.DataSource = Enum.GetValues(typeof(TrangThaiPhong))
                .Cast<TrangThaiPhong>()
                .Select(x => new
                {
                    Value = x,
                    Text = HienThiTrangThai(x)
                })
                .ToList();

            cbTrangThai.DisplayMember = "Text";
            cbTrangThai.ValueMember = "Value";
        }
        private void LoadTang()
        {
            cbTang.DataSource = tangService.LayDanhSachTang();
            cbTang.DisplayMember = "TenTang";
            cbTang.ValueMember = "TangId";
        }
        private void LoadLoaiPhong()
        {
            cbLoaiPhong.DataSource = loaiPhongService.LayDanhSachLoaiPhong();
            cbLoaiPhong.DisplayMember = "TenLoaiPhong";
            cbLoaiPhong.ValueMember = "LoaiPhongId";
        }
        private void LoadDanhSachPhong()
        {
            var ds = phongService.LayDanhSachPhong()
                .Select(p => new
                {
                    p.PhongId,
                    p.SoPhong,
                    TenTang = p.Tang.TenTang,
                    TenLoaiPhong = p.LoaiPhong.TenLoaiPhong,
                    TrangThai = p.TrangThai switch
                    {
                        TrangThaiPhong.Trong => "Trống",
                        TrangThaiPhong.DangDat => "Đang đặt",
                        TrangThaiPhong.DangO => "Đang ở",
                        TrangThaiPhong.DangDon => "Đang dọn",
                        TrangThaiPhong.BaoTri => "Bảo trì",
                        _ => ""
                    } ,// 👈 enum hiển thị
                    p.GhiChu
                }).ToList();

            dtgPhong.DataSource = ds;

            dtgPhong.Columns["PhongId"].HeaderText = "ID";
            dtgPhong.Columns["SoPhong"].HeaderText = "Số phòng";
            dtgPhong.Columns["TenTang"].HeaderText = "Tầng";
            dtgPhong.Columns["TenLoaiPhong"].HeaderText = "Loại phòng";
            dtgPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
            dtgPhong.Columns["GhiChu"].HeaderText = "Ghi Chú";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            Phong p = new Phong()
            {
                SoPhong = txtSoPhong.Text,
                TangId = Convert.ToInt32(cbTang.SelectedValue),
                LoaiPhongId = Convert.ToInt32(cbLoaiPhong.SelectedValue),
                TrangThai = (TrangThaiPhong)cbTrangThai.SelectedValue, // 👈 QUAN TRỌNG
                GhiChu = txtGhiChu.Text
            };

            if (phongService.ThemPhong(p))
            {
                MessageBox.Show("Thêm phòng thành công!");
                LoadDanhSachPhong();
                OnPhongChanged?.Invoke();
            }
            else
            {
                MessageBox.Show("Trùng số phòng!");
            }
        }

        private void dtgPhong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dtgPhong.Rows[e.RowIndex];

            txtSoPhong.Text = row.Cells["SoPhong"].Value?.ToString();

            // Trạng thái
            string tt = row.Cells["TrangThai"].Value?.ToString();
            string trangThai = row.Cells["TrangThai"].Value.ToString();

            cbTrangThai.SelectedValue = Enum.GetValues(typeof(TrangThaiPhong))
                .Cast<TrangThaiPhong>()
                .FirstOrDefault(x => HienThiTrangThai(x) == trangThai);

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgPhong.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgPhong.CurrentRow.Cells["PhongId"].Value);

            Phong p = new Phong()
            {
                PhongId = id,
                SoPhong = txtSoPhong.Text,
                TangId = Convert.ToInt32(cbTang.SelectedValue),
                LoaiPhongId = Convert.ToInt32(cbLoaiPhong.SelectedValue),
                TrangThai = (TrangThaiPhong)cbTrangThai.SelectedValue,
                GhiChu = txtGhiChu.Text
            };

            if (phongService.SuaPhong(p))
            {
                MessageBox.Show("Sửa thành công!");
                LoadDanhSachPhong();
            }
            else
            {
                MessageBox.Show("Không sửa được (phòng đang sử dụng)!");
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            if (dtgPhong.CurrentRow == null) return;

            int id = Convert.ToInt32(dtgPhong.CurrentRow.Cells["PhongId"].Value);

            if (phongService.XoaPhong(id))
            {
                MessageBox.Show("Xóa thành công!");
                LoadDanhSachPhong();
            }
            else
            {
                MessageBox.Show("Không xóa được!");
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtSoPhong.Clear();

            // Reset ComboBox
            cbTang.SelectedIndex = -1;
            cbTrangThai.SelectedIndex = -1;

            // Reset trạng thái về mặc định (Trống)
            cbLoaiPhong.SelectedIndex = -1;

            // Enable nhập mã nếu có
            txtSoPhong.Focus();

            // Disable nút sửa + xóa
            btnSua.Enabled = false;
            btnxoa.Enabled = false;
        }
        private string HienThiTrangThai(TrangThaiPhong tt)
        {
            switch (tt)
            {
                case TrangThaiPhong.Trong: return "Trống";
                case TrangThaiPhong.DangDat: return "Đang đặt";
                case TrangThaiPhong.DangO: return "Đang ở";
                case TrangThaiPhong.DangDon: return "Đang dọn";
                case TrangThaiPhong.BaoTri: return "Bảo trì";
                default: return "";
            }
        }

        private void cbTrangThai_Format(object sender, ListControlConvertEventArgs e)
        {
           
                
        }
    }
}
