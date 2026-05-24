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
using System.Data.SqlClient;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmDanhMucSanPham : Form
    {
        public frmDanhMucSanPham()
        {
            InitializeComponent();
        }

        //Tạo các đối tượng từ tầng BLL, DTO
        SanPham_BLL spBLL = new SanPham_BLL();
        SanPham_DTO spDTO = null;
        LoaiSanPham_BLL lspBLL = new LoaiSanPham_BLL();


        private void frmDanhMucSanPham_Load(object sender, EventArgs e)
        {
            DGVSanPham.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGVSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVSanPham.DataSource = spBLL.LoadSanPham();
            cboMaLoai.DataSource = lspBLL.LoadLoaiSanPham();
            cboMaLoai.DisplayMember = "MaLoai";
            cboSize.Items.Add("S");
            cboSize.Items.Add("M");
            cboSize.Items.Add("L");
            cboSize.Items.Add("XL");
            cboSize.Items.Add("XXL");
            cboSize.Items.Add("XXXL");
        }

        //THEM SANPHAM
        private void btnThem_Click(object sender, EventArgs e)
        {
            
            if (this.txtMaSP.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã Sản Phẩm ");
                txtMaSP.Focus();
            }

            else if (this.txtTenSP.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tên Sản Phẩm ");
                txtTenSP.Focus();
            }

            else if (this.txtDVTinh.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền Đơn Vị Tính ");
                txtDVTinh.Focus();
            }

            else if (this.cboSize.SelectedItem == null)
            {
                MessageBox.Show(" Vui lòng chọn size ");
                cboSize.Focus();
            }

            else if (this.txtMauSac.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng chọn màu sắc ");
                txtMauSac.Focus();
            }

            else if (this.nudGiaBan.Value == 0)
            {
                MessageBox.Show(" Vui lòng điền Giá Bán ");
                nudGiaBan.Focus();
            }


            else
            {
                spDTO = new SanPham_DTO();
                spDTO.MaSP = txtMaSP.Text;
                spDTO.TenSP = txtTenSP.Text;
                spDTO.DVTinh = txtDVTinh.Text;
                spDTO.MauSac = txtMauSac.Text;
                spDTO.Size = cboSize.Text;
                spDTO.GiaBan = decimal.Parse(nudSoLuong.Value.ToString());
                spDTO.SoLuong = int.Parse(nudSoLuong.Value.ToString());
                spDTO.MaLoai = cboMaLoai.Text;

                //KiemTra thongtin
                if (spBLL.ThemSanPham(spDTO) == true)
                {
                    MessageBox.Show("Thêm thành công", "THÔNG BÁO");
                    DGVSanPham.DataSource = spBLL.LoadSanPham();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại\n" + "Mã " + txtMaSP.Text.Trim() + " bị trùng lặp", "THÔNG BÁO");
                }
            }
        }

        //SUA SANPHAM
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            spDTO = new SanPham_DTO();
            spDTO.MaSP = txtMaSP.Text;
            spDTO.TenSP = txtTenSP.Text;
            spDTO.DVTinh = txtDVTinh.Text;
            spDTO.MauSac = txtMauSac.Text;
            spDTO.Size = cboSize.Text;
            spDTO.GiaBan = decimal.Parse(nudGiaBan.Value.ToString());
            spDTO.SoLuong = int.Parse(nudSoLuong.Value.ToString());
            spDTO.MaLoai = cboMaLoai.Text;

            //KiemTra thongtin
            if (spBLL.SuaSanPham(spDTO) == true)
            {
                MessageBox.Show("Sửa thành công", "THÔNG BÁO");
                DGVSanPham.DataSource = spBLL.LoadSanPham();
            }
            else
            {
                MessageBox.Show("SỬA THẤT BẠI\n Không được sửa mã sản phẩm", "THÔNG BÁO");
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            spDTO = new SanPham_DTO();
            //Kiểm tra có dòng nào được chọn không
            if (DGVSanPham.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("Bạn muốn xoá SanPham có mã là " + txtMaSP.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    spDTO.MaSP = txtMaSP.Text;

                    //Kiểm tra đã xoá sp vào CSDL hay chưa
                    if (spBLL.XoaSanPham(spDTO) == true)
                    {
                        MessageBox.Show("Xoá thành công", "THÔNG BÁO");
                        DGVSanPham.DataSource = spBLL.LoadSanPham();
                    }
                    else
                    {
                        MessageBox.Show("Xoá thất bại, Sản Phẩm này có thể nằm trong các bảng sau:\n chi tiết phiếu Nhập, chi tiết phiếu Xuất, Phiếu Đổi Trả, Chi tiết hóa đơn", "THÔNG BÁO");
                    }
                }
            }
        }

        //CHON THONG TIN SAN PHAM
        private void DGVSanPham_Click(object sender, EventArgs e)
        {
            //Kiểm tra có dòng nào được chọn không
            if (DGVSanPham.SelectedRows != null)
            {
                //Load dữ liệu từ dòng được chọn trong dgv vào các control
                DataGridViewRow dr = DGVSanPham.SelectedRows[0];
                txtMaSP.Text = dr.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = dr.Cells["TenSP"].Value.ToString();
                txtDVTinh.Text = dr.Cells["DVTinh"].Value.ToString();
                txtMauSac.Text = dr.Cells["MauSac"].Value.ToString();
                cboSize.Text = dr.Cells["Size"].Value.ToString();
                nudGiaBan.Text = dr.Cells["GiaBan"].Value.ToString();
                nudSoLuong.Text = dr.Cells["SoLuong"].Value.ToString();
                cboMaLoai.Text = dr.Cells["MaLoai"].Value.ToString();
            }
        }


        //TIM KIEM SAN PHAM
        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            DGVSanPham.DataSource = spBLL.TimSanPham(txtMaSP0.Text);
        }

        //CHUYEN SANG FORM MALOAI
        private void btnMaLoai_Click(object sender, EventArgs e)
        {
            frmLoaiSanPham frmLSP = new frmLoaiSanPham();
            frmLSP.Show();
        }

        //LOAD LAI FORM
        private void btnLoad_Click(object sender, EventArgs e)
        {
            //Load lại form
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            txtDVTinh.Text = "";
            txtMauSac.Text = "";
            cboSize.Text = "";
            nudGiaBan.Text = "";
            nudSoLuong.Text = "";
            cboMaLoai.Text = "";

            //Load timkiem
            txtMaSP0.Text = "";

            //Load data
            DGVSanPham.DataSource = spBLL.LoadSanPham();

        }

        //---- CHECK LỖI CỦA CÁC CHỨC NĂNG ----//

        //Check lỗi mã sản phẩm
        private void txtMaSP_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control.Text.Length > 5)
            {
                this.loi1.SetError(control, "Phải nhập đúng 5 ký tự, XIN VUI LÒNG NHẬP LẠI");
            }
            else
                this.loi1.Clear();
        }

        private void txtMaSP0_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control.Text.Length > 5)
            {
                this.loi1.SetError(control, "Phải nhập đúng 5 ký tự, XIN VUI LÒNG NHẬP LẠI");
            }
            else
                this.loi1.Clear();
        }
    }
}
