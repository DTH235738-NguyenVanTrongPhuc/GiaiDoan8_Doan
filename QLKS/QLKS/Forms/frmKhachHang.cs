using QLKS.Data.Entity.Nhom_KhachHang;
using QLKS.Data.Enums;
using QLKS.Services.Nhom_KhachHang;
using QLKS.Services.Nhom_NhanVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace QLKS.Forms
{
    public partial class frmKhachHang : Form
    {
        private KhachHangService khachHangService = new KhachHangService();
        private LoaiKhachHangService loaiKhachService = new LoaiKhachHangService();

        public frmKhachHang()
        {
            InitializeComponent();
            dtgKH.CellClick += dtgKH_CellContentClick;
        }

        private void BatTatChucNang(bool giaTri)
        {
            txtmaKhachHang.Enabled = giaTri;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadLoaiKhach();      // load combobox loại khách
            LoadDanhSachKhachHang();
        }
        private void LoadLoaiKhach()
        {
            var dsLoaiKhach = loaiKhachService.LayDanhSachLoaihKhachHang();
            cboKhachHang.DataSource = dsLoaiKhach;
            cboKhachHang.DisplayMember = "TenLoaiKhach";   // hiển thị tên loại
            cboKhachHang.ValueMember = "LoaiKhachId";     // giá trị là ID
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadDanhSachKhachHang()
        {
            var dsKH = khachHangService.LayDanhSachKhachHang()
                .Select(kh => new
                {
                    kh.KhachHangId,
                    kh.MaKH,
                    kh.HoTen,
                    kh.DienThoai,
                    kh.Email,
                    kh.DiaChi,
                    kh.CCCD,
                    kh.QuocTich,
                    NgaySinh = kh.NgaySinh.HasValue ? kh.NgaySinh.Value.ToShortDateString() : "",
                    GioiTinh = kh.GioiTinh.ToString(),
                    TenLoaiKhach = kh.LoaiKhach.TenLoaiKhach  // hiển thị tên loại khách
                }).ToList();

            dtgKH.AutoGenerateColumns = true;
            dtgKH.DataSource = dsKH;

            dtgKH.Columns["MaKH"].HeaderText = "Mã KH";
            dtgKH.Columns["KhachHangId"].HeaderText = "ID";
            dtgKH.Columns["HoTen"].HeaderText = "Họ Tên";
            dtgKH.Columns["DienThoai"].HeaderText = "Điện Thoại";
            dtgKH.Columns["Email"].HeaderText = "Email";
            dtgKH.Columns["DiaChi"].HeaderText = "Địa Chỉ";
            dtgKH.Columns["CCCD"].HeaderText = "CCCD";
            dtgKH.Columns["QuocTich"].HeaderText = "Quốc Tịch";
            dtgKH.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            dtgKH.Columns["GioiTinh"].HeaderText = "Giới Tính";
            dtgKH.Columns["TenLoaiKhach"].HeaderText = "Loại Khách";
        }



        private void btnSua_Click(object sender, EventArgs e)
        {
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
           btnXoa.Enabled = false;
            btnSua.Enabled = false;
            txtHoTen.Clear();
            txtCCCD.Clear();    
            txtQuocTich.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtmaKhachHang.Clear();

            rdNam.Checked = true;
        }

        private void dtgKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            BatTatChucNang(false);
            // Nếu click header hoặc ngoài vùng dữ liệu
            if (e.RowIndex < 0) return;

            // Lấy dòng hiện tại
            DataGridViewRow row = dtgKH.Rows[e.RowIndex];

            // Đổ dữ liệu lên các TextBox
            txtmaKhachHang.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            txtDienThoai.Text = row.Cells["DienThoai"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
            txtCCCD.Text = row.Cells["CCCD"].Value?.ToString() ?? "";
            txtQuocTich.Text = row.Cells["QuocTich"].Value?.ToString() ?? "";

            // DateTimePicker NgaySinh
            DateTime ngaySinh;
            if (DateTime.TryParse(row.Cells["NgaySinh"].Value?.ToString(), out ngaySinh))
            {
                dtNgaySinh.Value = ngaySinh;
            }

            // ComboBox LoaiKhach
            string tenLoai = row.Cells["TenLoaiKhach"].Value?.ToString() ?? "";
            cboKhachHang.SelectedIndex = cboKhachHang.FindStringExact(tenLoai);

            // RadioButton GioiTinh
            string gt = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            if (gt == "Nam")
            {
                rdNam.Checked = true;
            }
            else
            {
                rdNU.Checked = true;
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {

            if (dtgKH.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }

            int khId = Convert.ToInt32(dtgKH.CurrentRow.Cells["KhachHangId"].Value);

            KhachHang kh = new KhachHang()
            {
                KhachHangId = khId,
                MaKH=txtmaKhachHang.Text,
                HoTen = txtHoTen.Text,
                DienThoai = txtDienThoai.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                CCCD = txtCCCD.Text,
                QuocTich = txtQuocTich.Text,
                NgaySinh = dtNgaySinh.Value,
                GioiTinh = rdNam.Checked ? GioiTinh.Nam : GioiTinh.Nu,
                LoaiKhachId = Convert.ToInt32(cboKhachHang.SelectedValue)
            };

            bool ketQua = khachHangService.SuaKhachHang(kh);
            if (ketQua)
            {
                MessageBox.Show("Sửa khách hàng thành công!");
                LoadDanhSachKhachHang();
            }
            else
            {
                MessageBox.Show("Sửa thất bại! Không tìm thấy khách hàng.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgKH.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            int nhanVienId = Convert.ToInt32(dtgKH.CurrentRow.Cells["KhachHangId"].Value);

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa nhân viên này không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                bool ketQua = khachHangService.XoaKhachHang(nhanVienId);

                if (ketQua)
                {
                    MessageBox.Show("Xóa nhân viên thành công!");
                    LoadDanhSachKhachHang();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên!");
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                KhachHang kh = new KhachHang()
                {
                    MaKH = txtmaKhachHang.Text,
                    HoTen = txtHoTen.Text,
                    DienThoai = txtDienThoai.Text,
                    Email = txtEmail.Text,
                    DiaChi = txtDiaChi.Text,
                    CCCD = txtCCCD.Text,
                    QuocTich = txtQuocTich.Text,
                    NgaySinh = dtNgaySinh.Value,
                    GioiTinh = rdNam.Checked ? GioiTinh.Nam : GioiTinh.Nu,
                    LoaiKhachId = Convert.ToInt32(cboKhachHang.SelectedValue)
                };

                bool ketQua = khachHangService.ThemKhachHang(kh);

                if (ketQua)
                {
                    MessageBox.Show("Thêm khách hàng thành công!");
                    LoadDanhSachKhachHang();
                    btnXoa.Enabled = true;
                    btnSua.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Thêm thất bại! .");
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

                MessageBox.Show("Lỗi khi thêm khách hàng:\n" + loi);
            }
        }
        private bool KiemTraDuLieu()
        {

            if (string.IsNullOrWhiteSpace(txtmaKhachHang.Text))
            {
                MessageBox.Show("Không được để trống mã khách hàng!");
                txtmaKhachHang.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Không được để trống Họ tên!");
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                MessageBox.Show("Không được để trống Điện thoại!");
                txtDienThoai.Focus();
                return false;
            }

            if (!txtDienThoai.Text.All(char.IsDigit))
            {
                MessageBox.Show("Điện thoại phải là số!");
                txtDienThoai.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Không được để trống Email!");
                txtEmail.Focus();
                return false;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Email không hợp lệ!");
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Không được để trống Địa chỉ!");
                txtDiaChi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                MessageBox.Show("Không được để trống CCCD!");
                txtCCCD.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtQuocTich.Text))
            {
                MessageBox.Show("Không được để trống Quốc tịch!");
                txtQuocTich.Focus();
                return false;
            }

            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại khách!");
                cboKhachHang.Focus();
                return false;
            }

            return true;
        }

    }
}
