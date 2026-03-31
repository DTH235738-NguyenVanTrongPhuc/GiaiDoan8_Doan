using QLKS.Data.Entity.Nhom_CauTrucPhong;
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
    public partial class frmMain : Form
    {
        private PhongService phongService = new PhongService();
        private Form currentFormChild;
        Random rd = new Random();
        public frmMain()
        {
            InitializeComponent();
        }

        private void PictureBoxUser_Click(object sender, EventArgs e)
        {
            contextMenuStrip1.Show(PictureBoxUser, new Point(0, PictureBoxUser.Height));
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            frmNhanVien nv = new frmNhanVien();
            nv.Show();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            ActivateButton((Guna.UI2.WinForms.Guna2Button)sender);

            frmPhong f = new frmPhong();

            f.OnPhongChanged += LoadPhongToUI; // 👈 nối event

            OpenChildForm(f);
        }
        private void ActivateButton(Guna.UI2.WinForms.Guna2Button btn)
        {
            foreach (Control c in panelSidebar.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2Button b)
                    b.FillColor = Color.FromArgb(70, 90, 200);
            }

            btn.FillColor = Color.FromArgb(100, 120, 255);
        }



        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadPhongToUI();

        }
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
                currentFormChild.Close();

            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelContent.Controls.Clear();
            panelContent.Controls.Add(childForm);

            flpPhong.Visible = false; // 👈 ẩn dashboard

            childForm.Show();
        }

        private Panel TaoOPhong(int phongId, string soPhong, string trangThai)
        {
            var p = new Guna.UI2.WinForms.Guna2Panel();
            p.Width = 120;
            p.Height = 130;
            p.Margin = new Padding(5);
            p.BorderRadius = 15;
            p.FillColor = Color.White;
            p.ShadowDecoration.Enabled = true;

            // 🎨 Màu theo trạng thái
            Color mau = Color.Gray;
            switch (trangThai)
            {
                case "Trống": mau = Color.LightGreen; break;
                case "Đang ở": mau = Color.IndianRed; break;
                case "Đang đặt": mau = Color.Orange; break;
                case "Bảo trì": mau = Color.Gray; break;
            }

            // 🏠 ICON
            var icon = new Guna.UI2.WinForms.Guna2PictureBox();
            icon.Image = Image.FromFile(Application.StartupPath + "\\Images\\house.png"); // 👉 thêm icon vào resource
            icon.SizeMode = PictureBoxSizeMode.Zoom;
            icon.Width = 40;
            icon.Height = 40;
            icon.Top = 10;
            icon.Left = (p.Width - icon.Width) / 2;

            // 🔢 Số phòng
            Label lblSo = new Label();
            lblSo.Text = soPhong;
            lblSo.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSo.Top = 55;
            lblSo.Width = p.Width;
            lblSo.TextAlign = ContentAlignment.MiddleCenter;

            // 📊 Trạng thái
            Label lblTT = new Label();
            lblTT.Text = trangThai;
            lblTT.ForeColor = mau;
            lblTT.Top = 80;
            lblTT.Width = p.Width;
            lblTT.TextAlign = ContentAlignment.MiddleCenter;

            // 💾 lưu ID
            p.Tag = phongId;

            // 🖱 click
            p.Cursor = Cursors.Hand;
            p.Click += (s, e) =>
            {
                MessageBox.Show("Mã phòng: " + phongId);
            };

            // Hover effect
            p.MouseEnter += (s, e) => p.FillColor = Color.FromArgb(240, 240, 255);
            p.MouseLeave += (s, e) => p.FillColor = Color.White;

            p.Controls.Add(icon);
            p.Controls.Add(lblSo);
            p.Controls.Add(lblTT);

            return p;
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
        private void LoadPhongToUI()
        {
            flpPhong.Controls.Clear();

            var ds = phongService.LayDanhSachPhong();

            foreach (var p in ds)
            {
                string trangThai = HienThiTrangThai(p.TrangThai);

                Panel oPhong = TaoOPhong(p.PhongId, p.SoPhong, trangThai);
                flpPhong.Controls.Add(oPhong);
            }
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
                currentFormChild.Close();

            panelContent.Controls.Clear();

            flpPhong.Visible = true;   // 👈 hiện lại
            flpPhong.BringToFront();

            LoadPhongToUI(); // load lại phòng
        }
    }
}
