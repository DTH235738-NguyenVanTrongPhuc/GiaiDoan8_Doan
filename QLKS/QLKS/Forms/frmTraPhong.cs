using Microsoft.EntityFrameworkCore;
using QLKS.Data.QLKS;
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
    public partial class frmTraPhong : Form
    {
        private readonly QLKSContext context = new QLKSContext();
        private readonly TraPhongService traPhongService = new TraPhongService();
        private int _datPhongId;
        private int _nhanPhongId;
        public frmTraPhong(int datPhongId,
            string maDatPhong,  
            string tenKH,
            string maPhong,
            DateTime ngayDat,
            DateTime ngayNhan,
            DateTime ngayTra)
        {
            InitializeComponent();
            _datPhongId = datPhongId;

            txtMaDatPhong.Text = maDatPhong;
            txtkhachHang.Text = tenKH;
            txtMaPhong.Text = maPhong;
            txtNgayDat.Text = ngayDat.ToString("dd/MM/yyyy");
            txtNgayNhan.Text = ngayNhan.ToString("dd/MM/yyyy");
            txtNgayTra.Text = ngayTra.ToString("dd/MM/yyyy");

            // Ngày trả thực tế
            txtdtthucte.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private void frmTraPhong_Load(object sender, EventArgs e)
        {
            var np = context.NhanPhongs
                .FirstOrDefault(x => x.DatPhongId == _datPhongId);

            if (np != null)
            {
                _nhanPhongId = np.NhanPhongId;

                // Ngày nhận thực tế
                txtNgayNhan.Text = np.ThoiGianNhan.ToString("dd/MM/yyyy HH:mm");
            }
        }

        private void btnTraPhong_Click(object sender, EventArgs e)
        {
            if (_nhanPhongId == 0)
            {
                MessageBox.Show("Không tìm thấy nhận phòng!");
                return;
            }

            var result = traPhongService.TraPhong(_nhanPhongId, txtGhiChu.Text);

            if (result)
            {
                MessageBox.Show("Trả phòng thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Không thể trả phòng!");
            }
        }
    }
    
}
