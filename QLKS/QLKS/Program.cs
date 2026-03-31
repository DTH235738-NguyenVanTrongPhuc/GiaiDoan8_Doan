using System;
using System.Collections.Generic;
using System.Text;
using QLKS.Forms;
using QLKS.Forms.Nhom_DanhMuc;
namespace QLKS
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
            {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Form chính chạy ở đây
            Application.Run(new frmDatPhong());
        }
    }
}

