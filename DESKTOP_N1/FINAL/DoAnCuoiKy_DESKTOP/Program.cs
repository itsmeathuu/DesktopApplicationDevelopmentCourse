using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnCuoiKy_DESKTOP
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Application.Run(new frmPhieuXuat());
            //Application.Run(new frmTrangChu());
            //Application.Run(new frmChiTietHoaDon());
            //Application.Run(new frmDoiTra());
            Application.Run(new frmDangNhap());

        }
    }
}
