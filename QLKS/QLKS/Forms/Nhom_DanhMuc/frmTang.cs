using QLKS.Data.Entity.Nhom_CauTrucPhong;
using QLKS.Services.Nhom_CauTrucPhong;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLKS.Forms.Nhom_DanhMuc
{
    public partial class frmTang : Form
    {
        private TangService tangService = new TangService();
        public frmTang()
        {
            InitializeComponent();
            dtgTang.CellClick += dtgTang_CellContentClick;
            LoadDanhSachTang();
        }

        private void frmTang_Load(object sender, EventArgs e)
        {
            dtgTang.BorderStyle = BorderStyle.None;
            dtgTang.EnableHeadersVisualStyles = false;
            dtgTang.ColumnHeadersDefaultCellStyle.BackColor = Color.DodgerBlue;
            dtgTang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dtgTang.RowTemplate.Height = 30;
        }
        private void LoadDanhSachTang()
        {
            var ds = tangService.LayDanhSachTang()
                .Select(t => new
                {
                    t.TangId,
                    t.MaTang,
                    t.TenTang,
                    t.SoTang,
                    t.GhiChu
                }).ToList();

            dtgTang.AutoGenerateColumns = true;
            dtgTang.DataSource = ds;

            dtgTang.Columns["TangId"].HeaderText = "ID";
            dtgTang.Columns["MaTang"].HeaderText = "Mã Tầng";
            dtgTang.Columns["TenTang"].HeaderText = "Tên Tầng";
            dtgTang.Columns["SoTang"].HeaderText = "Số Tầng";
            dtgTang.Columns["GhiChu"].HeaderText = "Ghi Chú";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenTang.Clear();
            txtSoTang.Clear();
            txtGhiChu.Clear();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgTang.CurrentRow == null)
            {
                MessageBox.Show("Chọn tầng cần sửa!");
                return;
            }

            int id = Convert.ToInt32(dtgTang.CurrentRow.Cells["TangId"].Value);

            Tang t = new Tang()
            {
                TangId = id,
                TenTang = txtTenTang.Text,
                MaTang = txtmaTang.Text,
                SoTang = int.Parse(txtSoTang.Text),
                GhiChu = txtGhiChu.Text
            };

            bool kq = tangService.SuaTang(t);

            if (kq)
            {
                MessageBox.Show("Sửa thành công!");
                LoadDanhSachTang();
            }
            else
            {
                MessageBox.Show("Không tìm thấy tầng!");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            Tang t = new Tang()
            {
                MaTang = txtmaTang.Text,
                TenTang = txtTenTang.Text,
                SoTang = int.Parse(txtSoTang.Text),
                GhiChu = txtGhiChu.Text
            };

            bool kq = tangService.ThemTang(t);

            if (kq)
            {
                MessageBox.Show("Thêm tầng thành công!");
                LoadDanhSachTang();
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            else
            {
                MessageBox.Show("Tên tầng đã tồn tại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtgTang.CurrentRow == null)
            {
                MessageBox.Show("Chọn tầng cần xóa!");
                return;
            }

            int id = Convert.ToInt32(dtgTang.CurrentRow.Cells["TangId"].Value);

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Xác nhận",
                MessageBoxButtons.YesNo
            );

            if (rs == DialogResult.Yes)
            {
                bool kq = tangService.XoaTang(id);

                if (kq)
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadDanhSachTang();
                }
                else
                {
                    MessageBox.Show("Không thể xóa (có phòng trong tầng)!");
                }
            }
        }
       
        private bool KiemTraDuLieu()
        {

            if (string.IsNullOrWhiteSpace(txtmaTang.Text))
            {
                MessageBox.Show("Không được để trống mã Tầng!");
                txtmaTang.Focus();
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtSoTang.Text))
            {
                MessageBox.Show("Không được để trống Số Tầng!");
                txtSoTang.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenTang.Text))
            {
                MessageBox.Show("Không được để trống Tên Tầng!");
                txtTenTang.Focus();
                return false;
            }
            return true;
        }

        private void dtgTang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dtgTang.Rows[e.RowIndex];
            txtmaTang.Text = row.Cells["MaTang"].Value?.ToString() ?? "";
            txtTenTang.Text = row.Cells["TenTang"].Value?.ToString() ?? "";
            txtSoTang.Text = row.Cells["SoTang"].Value?.ToString() ?? "";
            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";
        }
    }
}

