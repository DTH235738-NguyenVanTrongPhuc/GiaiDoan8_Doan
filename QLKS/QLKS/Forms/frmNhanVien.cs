using QLKS.Data.Entity.Nhom_NhanVien;
using QLKS.Data.QLKS;
using QLKS.Services.Nhom_NhanVien;
using QLKS.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace QLKS.Forms
{
    public partial class frmNhanVien : Form
    {

        QLKSContext context = new QLKSContext();
        private NhanVienService nhanVienService = new NhanVienService();
        private ChucVuService chucVuService = new ChucVuService();
        public frmNhanVien()
        {
            InitializeComponent();
            dtgridviewNV.CellClick += dtgridviewNV_CellContentClick;
        }
        


        private void BatTatChucNang(bool giaTri)
        {
            txtMa.Enabled = giaTri;
        }




        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;
            try
            {
                NhanVien nv = new NhanVien()
                {
                    TenNhanVien = txtTenNhanVien.Text,
                    MaNV = txtMa.Text,
                    GioiTinh = rdNam.Checked ? GioiTinh.Nam : GioiTinh.Nu,
                    NgaySinh = dtNgaySinh.Value,
                    SoDienThoai = txtSoDienThoai.Text,
                    DiaChi = txtDiaChi.Text,
                    NgayVaoLam = dtNgayVaoLam.Value,
                    ChucVuId = Convert.ToInt32(cboChucVu.SelectedValue),
                    TrangThai = rdHoatDong.Checked
                };

                bool ketQua = nhanVienService.ThemNhanVien(nv);

                if (ketQua)
                {
                    MessageBox.Show("Thêm nhân viên thành công!");
                    LoadDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
            catch (Exception ex)
            {
                string loi = ex.Message;

                if (ex.InnerException != null)
                {
                    loi += "\n\nInner: " + ex.InnerException.Message;
                }

                if (ex.InnerException?.InnerException != null)
                {
                    loi += "\n\nInner 2: " + ex.InnerException.InnerException.Message;
                }

                MessageBox.Show("Lỗi khi thêm nhân viên:\n" + loi);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Clear dữ liệu
            txtTenNhanVien.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            
            // Reset ngày
            dtNgaySinh.Value = DateTime.Now;
            dtNgayVaoLam.Value = DateTime.Now;

            // Reset giới tính
            rdNam.Checked = true;
        }

        private void frmNhanVien_Load_1(object sender, EventArgs e)
        {

            LoadChucVu();          // Load chức vụ lên combobox
            LoadDanhSachNhanVien();

        }
        private void LoadDanhSachNhanVien()
        {
            var dsNV = nhanVienService.LayDanhSachNhanVien()
                .Select(nv => new
                {
                    nv.NhanVienId,
                    nv.MaNV,
                    nv.TenNhanVien,
                    GioiTinh = nv.GioiTinh.ToString(),
                    NgaySinh = nv.NgaySinh.ToShortDateString(),
                    nv.SoDienThoai,
                    nv.DiaChi,
                    NgayVaoLam= nv.NgayVaoLam.ToShortDateString(),
                    TrangThai = nv.TrangThai ? "Hoạt động" : "Nghỉ",
                    TenChucVu = nv.ChucVu != null ? nv.ChucVu.TenChucVu : ""   // hiển thị tên chức vụ
                })
                .ToList();

            dtgridviewNV.AutoGenerateColumns = true;
            dtgridviewNV.DataSource = dsNV;
            dtgridviewNV.Columns["NhanVienId"].HeaderText = "ID";
            dtgridviewNV.Columns["MaNV"].HeaderText = "Mã NV";
            dtgridviewNV.Columns["TenNhanVien"].HeaderText = "Tên Nhân Viên";
            dtgridviewNV.Columns["GioiTinh"].HeaderText = "Giới Tính";
            dtgridviewNV.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            dtgridviewNV.Columns["SoDienThoai"].HeaderText = "Điện Thoại";
            dtgridviewNV.Columns["DiaChi"].HeaderText = "Địa Chỉ";
            dtgridviewNV.Columns["NgayVaoLam"].HeaderText = "Ngày Vào Làm";
            dtgridviewNV.Columns["TrangThai"].HeaderText = "Trạng Thái";
            dtgridviewNV.Columns["TenChucVu"].HeaderText = "Chức Vụ";
        }

        private void LoadChucVu()
        {
            var dsChucVu = chucVuService.LayDanhSachChucVu(); // hoặc context.ChucVus.ToList()
            cboChucVu.DataSource = dsChucVu;
            cboChucVu.DisplayMember = "TenChucVu";
            cboChucVu.ValueMember = "ChucVuId";
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgridviewNV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            int nhanVienId = Convert.ToInt32(dtgridviewNV.CurrentRow.Cells["NhanVienId"].Value);

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa nhân viên này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                bool ketQua = nhanVienService.XoaNhanVien(nhanVienId);

                if (ketQua)
                {
                    MessageBox.Show("Xóa nhân viên thành công!");
                    LoadDanhSachNhanVien();
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên!");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            if (dtgridviewNV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            int nhanVienId = Convert.ToInt32(dtgridviewNV.CurrentRow.Cells["NhanVienId"].Value);

            NhanVien nv = new NhanVien()
            {
                NhanVienId = nhanVienId,
                MaNV = txtMa.Text,
                TenNhanVien = txtTenNhanVien.Text,
                GioiTinh = rdNam.Checked ? GioiTinh.Nam : GioiTinh.Nu,
                NgaySinh = dtNgaySinh.Value,
                SoDienThoai = txtSoDienThoai.Text,
                DiaChi = txtDiaChi.Text,
                NgayVaoLam = dtNgayVaoLam.Value,
                ChucVuId = Convert.ToInt32(cboChucVu.SelectedValue),
                TrangThai = rdHoatDong.Checked
            };

            bool ketQua = nhanVienService.SuaNhanVien(nv);

            if (ketQua)
            {
                MessageBox.Show("Sửa nhân viên thành công!");
                LoadDanhSachNhanVien();
            }
            else
            {
                MessageBox.Show("Sửa thất bại! Không tìm thấy nhân viên.");
            }
        }

        private void dtgridviewNV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BatTatChucNang(false);
            // Nếu click header hoặc ngoài vùng dữ liệu
            if (e.RowIndex < 0) return;

            // Lấy dòng hiện tại
            DataGridViewRow row = dtgridviewNV.Rows[e.RowIndex];

            // Đổ dữ liệu lên các TextBox
            txtMa.Text = row.Cells["MaNV"].Value?.ToString() ?? "";
            txtTenNhanVien.Text = row.Cells["TenNhanVien"].Value?.ToString() ?? "";
            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";

            string tt = row.Cells["TrangThai"].Value?.ToString() ?? "Hoạt động";
            rdHoatDong.Checked = tt == "Hoạt động";
            rdNghi.Checked = tt == "Nghỉ";


            // DateTimePicker NgaySinh
            DateTime ngaySinh;
            if (DateTime.TryParse(row.Cells["NgaySinh"].Value?.ToString(), out ngaySinh))
            {
                dtNgaySinh.Value = ngaySinh;
            }

            // ComboBox LoaiKhach
            string tenchucvu = row.Cells["TenChucVu"].Value?.ToString() ?? "";
            cboChucVu.SelectedIndex = cboChucVu.FindStringExact(tenchucvu);

            // RadioButton GioiTinh
            string gt = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            if (gt == "Nam")
            {
                rdNam.Checked = true;
            }
            else
            {
                rdNu.Checked = true;
            }
        }
        private bool KiemTraDuLieu()
        {

            if (string.IsNullOrWhiteSpace(txtMa.Text))
            {
                MessageBox.Show("Không được để trống mã nhân viên!");
                txtMa.Focus();
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtTenNhanVien.Text))
            {
                MessageBox.Show("Không được để trống tên nhân viên!");
                txtTenNhanVien.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Không được để trống số điện thoại!");
                txtSoDienThoai.Focus();
                return false;
            }

            if (!txtSoDienThoai.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải là số!");
                txtSoDienThoai.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Không được để trống địa chỉ!");
                txtDiaChi.Focus();
                return false;
            }

            if (cboChucVu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chức vụ!");
                cboChucVu.Focus();
                return false;
            }

            return true;
        }
    }
}
