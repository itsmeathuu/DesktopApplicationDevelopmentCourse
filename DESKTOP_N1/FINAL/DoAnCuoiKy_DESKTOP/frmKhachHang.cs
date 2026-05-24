using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }

        //Tạo các đối tượng từ tầng BLL, DTO
        KhachHang_BLL khBLL = new KhachHang_BLL();
        KhachHang_DTO khDTO = null;


        //LOAD KHACHHANG
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            DGVKhachHang.DataSource = khBLL.LoadKhachHang();
            cboGioiTinh.DisplayMember = "GioiTinh";
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");

            //Chỉnh kích thước cho đẹp
            DGVKhachHang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DGVKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGVKhachHang.AutoResizeColumn(1);
            DGVKhachHang.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        //THEM KHACHHANG
        private void btnThem_Click(object sender, EventArgs e)
        {
            //Check thong tin xem co dien vao hay chua
            if (this.txtMaKH.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã khách hàng ");
                txtMaKH.Focus();
            }

            else
             if (this.txtTenKH.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tên khách hàng ");
                txtTenKH.Focus();
            }

            else
            {
                //Lấy giá trị từ các control gán vào đối tượng khDTO
                khDTO = new KhachHang_DTO();
                khDTO.MaKH = txtMaKH.Text;
                khDTO.TenKH = txtTenKH.Text;
                khDTO.NgaySinhKH = dtpNgSinh.Value;
                khDTO.GioiTinh = cboGioiTinh.Text;
                khDTO.DiaChi = txtDiaChi.Text;
                khDTO.SDT = txtSDT.Text;

                //KiemTra thongtin
                if (khBLL.ThemKhachHang(khDTO) == true)
                {
                    MessageBox.Show("Thêm thành công", "THÔNG BÁO");
                    DGVKhachHang.DataSource = khBLL.LoadKhachHang();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại\n" + "Mã " + txtMaKH.Text.Trim() + " bị trùng lặp", "THÔNG BÁO");
                }
            }
        }

        //XOA KHACHHANG
        private void btnXoa_Click(object sender, EventArgs e)
        {
            khDTO = new KhachHang_DTO();
            //Kiểm tra có dòng nào được chọn không
            if (DGVKhachHang.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("Bạn muốn xoá khách hàng có mã là " + txtMaKH.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    khDTO.MaKH = txtMaKH.Text;
                    //Gọi nghiệp vụ xoá
                    //Kiểm tra đã xoá vào CSDL hay chưa
                    if (khBLL.XoaKhachHang(khDTO) == true)
                    {
                        MessageBox.Show("Xoá thành công", "THÔNG BÁO");
                        DGVKhachHang.DataSource = khBLL.LoadKhachHang();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại\n" + "bạn cần phải xóa " + txtMaKH.Text.Trim() + " trong bảng thuộc tính HOA_DON, PHIEU_DOI_TRA", "THÔNG BÁO");
                    }
                }
            }
        }


        //DONG TRANG WEB
        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn trở lại Trang chủ", "Thông báo", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
            if (dr == DialogResult.No)
            {
                dr = DialogResult.Cancel;
            }
        }

        //SUA KHACHHANG
        private void btnSua_Click(object sender, EventArgs e)
        {
            //Lấy giá trị từ các control gán vào đối tượng khDTO
            khDTO = new KhachHang_DTO();
            khDTO.MaKH = txtMaKH.Text;
            khDTO.TenKH = txtTenKH.Text;
            khDTO.NgaySinhKH = dtpNgSinh.Value;
            khDTO.GioiTinh = cboGioiTinh.Text;
            khDTO.DiaChi = txtDiaChi.Text;
            khDTO.SDT = txtSDT.Text;


            //B2: Gọi nghiệp vụ sửa
            //Kiểm tra đã sửa vào CSDL hay chưa
            if (khBLL.SuaKhachHang(khDTO) == true)
            {
                MessageBox.Show("Sửa thành công", "THÔNG BÁO");
                DGVKhachHang.DataSource = khBLL.LoadKhachHang();
            }
            else
            {
                MessageBox.Show("Sửa thất bại\n Không được sửa khóa chính Mã Khách Hàng", "THÔNG BÁO");
            }
        }

        //CHON THONG TIN
        private void DGVKhachHang_Click(object sender, EventArgs e)
        {
            //Kiểm tra có dòng nào được chọn không
            if (DGVKhachHang.SelectedRows != null)
            {
                //Load dữ liệu từ dòng được chọn trong dgv vào các control
                DataGridViewRow dr = DGVKhachHang.SelectedRows[0];
                txtMaKH.Text = dr.Cells["MaKH"].Value.ToString();
                txtTenKH.Text = dr.Cells["TenKH"].Value.ToString();
                dtpNgSinh.Text = dr.Cells["NgSinhKH"].Value.ToString();
                cboGioiTinh.Text = dr.Cells["GioiTinh"].Value.ToString();
                txtDiaChi.Text = dr.Cells["DiaChi"].Value.ToString();
                txtSDT.Text = dr.Cells["SDT"].Value.ToString();
            }
        }

        //TIMKIEMSANPHAM
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DGVKhachHang.DataSource = khBLL.TimKhachHang(txtTimKiem.Text);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            //Load lại thông tin
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            dtpNgSinh.Text = "";
            cboGioiTinh.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = " ";
            //Load lại tìm kiếm
            txtTimKiem.Text = "";
            //Load lại DataGridView
            DGVKhachHang.DataSource = khBLL.LoadKhachHang();
        }

        //---- CHECK LỖI CỦA CÁC CHỨC NĂNG ----//

        //Check lỗi Mã khách hàng
        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (control.Text.Length > 5)
            {
                this.loi1.SetError(control, "Phải nhập đúng 5 ký tự, XIN VUI LÒNG NHẬP LẠI");
            }
            else
                this.loi1.Clear();
        }

        //Check lỗi số điện thoại
        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            if (!Char.IsDigit(txtSDT.Text[txtSDT.Text.Length - 1]))
            {
                this.loi2.SetError(txtSDT, "Đây phải là số, XIN VUI LÒNG NHẬP LẠI");
            }
            else
                this.loi2.Clear();
        }

        //Check lỗi ngày sinh
        private void dtpNgSinh_ValueChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            if (!Char.IsDigit(control.Text[control.Text.Length - 1]))
            {
                this.loi4.SetError(control, "Đây phải là số xin vui lòng nhập lại");
            }
            else
                this.loi4.Clear();
        }

        //Check lỗi tìm kiếm sản phẩm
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
    }
}
