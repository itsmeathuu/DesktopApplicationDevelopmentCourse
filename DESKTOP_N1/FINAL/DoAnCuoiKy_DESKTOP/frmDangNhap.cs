using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using BLL;
using DTO;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmDangNhap : Form
    {
        TaiKhoan_BLL tkBLL = new TaiKhoan_BLL();
        public frmDangNhap()
        {
            InitializeComponent();
        }
        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = tkBLL.DangNhap(TxtTaiKhoan.Text, TxtMatKhau.Text);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo !", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                frmTrangChu f = new frmTrangChu(dt.Rows[0][2].ToString());

                f.Show();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác, xin vui lòng nhập lại !");
                TxtTaiKhoan.Focus();
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {

        }

        private void labelTaiKhoan_Click(object sender, EventArgs e)
        {

        }

        private void TxtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
