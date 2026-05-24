using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmLoaiSanPham : Form
    {
        public frmLoaiSanPham()
        {
            InitializeComponent();
        }

        //Tạo các đối tượng từ tầng BLL, DTO
        LoaiSanPham_BLL lspBLL = new LoaiSanPham_BLL();
        LoaiSanPham_DTO lspDTO = null;

        private void frmLoaiSanPham_Load(object sender, EventArgs e)
        {
            DGVLoaiSanPham.DataSource = lspBLL.LoadLoaiSanPham();
        }

        //THEM LOAI SAN PHAM
        private void btnThem_Click(object sender, EventArgs e)
        {
            //Check thong tin xem co dien vao hay chua
            if (this.txtMaLoai.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã loại ");
                txtMaLoai.Focus();
            }

            else
             if (this.txtTenLoai.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tên  loại ");
                txtTenLoai.Focus();
            }

            else
            {
                lspDTO = new LoaiSanPham_DTO();
                lspDTO.MaLoai = txtMaLoai.Text;
                lspDTO.TenLoai = txtTenLoai.Text;

                //KiemTra thongtin
                if (lspBLL.ThemLoaiSanPham(lspDTO) == true)
                {
                    MessageBox.Show("Thêm thành công", "THÔNG BÁO");
                    DGVLoaiSanPham.DataSource = lspBLL.LoadLoaiSanPham();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại\n" + "Mã " + txtMaLoai.Text.Trim() + " bị trùng lặp", "THÔNG BÁO");
                }
            }
        }

        //SUA LOAI SAN PHAM
        private void btnSua_Click(object sender, EventArgs e)
        {
            lspDTO = new LoaiSanPham_DTO();
            lspDTO.MaLoai = txtMaLoai.Text;
            lspDTO.TenLoai = txtTenLoai.Text;


            //KiemTra thongtin
            if (lspBLL.SuaLoaiSanPham(lspDTO) == true)
            {
                MessageBox.Show("Sửa thành công", "THÔNG BÁO");
                DGVLoaiSanPham.DataSource = lspBLL.LoadLoaiSanPham();
            }
            else
            {
                MessageBox.Show("Sửa thất bại\n Không được sửa khóa chính Mã Loại", "THÔNG BÁO");
            }
        }

        private void DGVLoaiSanPham_Click(object sender, EventArgs e)
        {
            //Kiểm tra có dòng nào được chọn không
            if (DGVLoaiSanPham.SelectedRows != null)
            {
                //Load dữ liệu từ dòng được chọn trong dgv vào các control
                DataGridViewRow dr = DGVLoaiSanPham.SelectedRows[0];
                txtMaLoai.Text = dr.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = dr.Cells["TenLoai"].Value.ToString();
            }
        }

        //XOA LOAI SAN PHAM
        private void btnXoa_Click(object sender, EventArgs e)
        {
            lspDTO = new LoaiSanPham_DTO();
            //Kiểm tra có dòng nào được chọn không
            if (DGVLoaiSanPham.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("Bạn muốn xoá LoaiSanPham có mã là " + txtMaLoai.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    lspDTO.MaLoai = txtMaLoai.Text;

                    //Kiểm tra đã xoá sp vào CSDL hay chưa
                    if (lspBLL.XoaLoaiSanPham(lspDTO) == true)
                    {
                        MessageBox.Show("Xoá thành công", "THÔNG BÁO");
                        DGVLoaiSanPham.DataSource = lspBLL.LoadLoaiSanPham();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại\n" + "bạn cần phải xóa " + txtMaLoai.Text.Trim() + " trong bảng thuộc tính SAN_PHAM", "THÔNG BÁO");
                    }
                }
            }
        }

        //VE LAI TRANG DANH MUC SAN PHAM
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //TIM KIEM SAN PHAM
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DGVLoaiSanPham.DataSource = lspBLL.TimLoaiSanPham(txtTimKiem.Text);
        }

        //---- CHECK LỖI CỦA CÁC CHỨC NĂNG ----//

        //Check lỗi Mã loãi
        private void txtMaLoai_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control.Text.Length > 5)
            {
                this.loi1.SetError(control, "Phải nhập đúng 5 ký tự, XIN VUI LÒNG NHẬP LẠI");
            }
            else
                this.loi1.Clear();
        }

        //Check lỗi tìm kiếm
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control.Text.Length > 5)
            {
                this.loi1.SetError(control, "Phải nhập đúng 5 ký tự, XIN VUI LÒNG NHẬP LẠI");
            }
            else
                this.loi1.Clear();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            //Load lại form
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";


            //Load timkiem
            txtTimKiem.Text = "";

            //Load data
            DGVLoaiSanPham.DataSource = lspBLL.LoadLoaiSanPham();
        }
    }
}
