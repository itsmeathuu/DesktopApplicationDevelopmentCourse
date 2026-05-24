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
using Final;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmTrangChu : Form
    {
        bool isThoat = true;
        string PhanQuyen = "";
        public frmTrangChu()
        {
            InitializeComponent();
        }
        public frmTrangChu(string PhanQuyen)
        {
            InitializeComponent();
            this.PhanQuyen = PhanQuyen;
        }
        private Form currentFormTrangChu;

        private void OpenTrangChuForm(Form trangchuForm)
        {
            if (currentFormTrangChu != null)
            {
                currentFormTrangChu.Close();
            }
            currentFormTrangChu = trangchuForm;
            trangchuForm.TopLevel = false;
            trangchuForm.FormBorderStyle = FormBorderStyle.None;
            trangchuForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(trangchuForm);
            panelMain.Tag = trangchuForm;
            trangchuForm.BringToFront();
            trangchuForm.Show();
        }
        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            isThoat = false;
            this.Close();
            frmDangNhap fdangnhap = new frmDangNhap();
            fdangnhap.Show();
            this.Hide();
        }

        private void frmTrangChu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isThoat)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn thoát", "Cảnh báo", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    e.Cancel = true;
            }
        }

        private void frmTrangChu_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (isThoat)
                Application.Exit();
        }

        private void BtnNhanVien_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin")
            {
                OpenTrangChuForm(new frmNhanVien());
            }
            else
            {
                MessageBox.Show("Vui lòng sử dụng tài khoản admin để sử dụng!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void BtnKhachHang_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin" || PhanQuyen == "user")
            {
                OpenTrangChuForm(new frmKhachHang());
            }
            else
            {
                MessageBox.Show("Bạn chưa được cho phép để sử dụng các chức năng!", "Thông báo", MessageBoxButtons.OK);
            }

        }

        private void BtnPhieuNhap_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin")
            {
                OpenTrangChuForm(new frmPhieuNhap());

            }
            else
            {
                MessageBox.Show("Vui lòng sử dụng tài khoản admin để sử dụng!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void BtnPhieuXuat_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin")
            {
                OpenTrangChuForm(new frmPhieuXuat());
            }
            else
            {
                MessageBox.Show("Vui lòng sử dụng tài khoản admin để sử dụng!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void BtnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin")
            {
                OpenTrangChuForm(new Taikhoan());
            }
            else
            {
                MessageBox.Show("Vui lòng sử dụng tài khoản admin để sử dụng!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {
            if (panelMain.Controls.Count > 0)
            {
                Control trangchuform = panelMain.Controls[0];
                trangchuform.Size = panelMain.ClientSize;
            }
        }

        private void BtnDanhMuc_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin" || PhanQuyen == "user")
            {
                OpenTrangChuForm(new frmDanhMucSanPham());
            }
            else
            {
                MessageBox.Show("Bạn chưa được cho phép để sử dụng các chức năng!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        
        

        private void BtnHoaDon_Click(object sender, EventArgs e)
        {
            if (PhanQuyen == "admin" || PhanQuyen == "user")
            {
                OpenTrangChuForm(new frmChiTietHoaDon(PhanQuyen));
            }
            else
            {
                MessageBox.Show("Bạn chưa được cho phép để sử dụng các chức năng!", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

       

        private void panelButton_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

            if (PhanQuyen == "admin" || PhanQuyen == "user")
            {
                OpenTrangChuForm(new frmDoiTra());
            }
            else
            {
                MessageBox.Show("Bạn chưa được cho phép để sử dụng các chức năng!", "Thông báo", MessageBoxButtons.OK);
            }
        }
    }
}
