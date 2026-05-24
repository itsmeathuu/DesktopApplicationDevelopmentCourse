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

namespace Final
{
    public partial class Taikhoan : Form
    {
        public Taikhoan()
        {
            InitializeComponent();
        }

        //Tạo các đối tượng từ tầng BLL, DTO
        TaiKhoan_BLL tkBLL = new TaiKhoan_BLL();
        TaiKhoan_DTO tkDTO = null;
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        private void Taikhoan_Load(object sender, EventArgs e)
        {
            dgvTaiKhoan.DataSource = tkBLL.LoadTaiKhoan();
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTaiKhoan.BorderStyle = BorderStyle.Fixed3D;
            CBoxMaNV.DataSource = nvBLL.LoadNhanVien();
            CBoxMaNV.DisplayMember = "MaNV";
            CBoxMaNV.ValueMember = "TenNV";
            string[] chucquyen = { "admin", "user" };
            CboChucQuyen.Items.AddRange(chucquyen);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (CBoxMaNV.Text == "")
            {
                MessageBox.Show("Bạn cần phải chọn nhân viên!", "THÔNG BÁO");
                CBoxMaNV.Focus();
            }
            else if (txtTaiKhoan.Text == "")
            {
                MessageBox.Show("Bạn cần phải nhập tên tài khoản!", "THÔNG BÁO");
                txtTaiKhoan.Focus();
            }
            else if (txtMatKhau.Text == "")
            {
                MessageBox.Show("Bạn cần phải nhập mật khẩu!", "THÔNG BÁO");
                txtMatKhau.Focus();
            }
            else if (CboChucQuyen.Text == "")
            {
                MessageBox.Show("Bạn cần phải chọn phân quyền!", "THÔNG BÁO");
                txtMatKhau.Focus();
            }
            else
            {
                //Lấy giá trị từ các control gán vào đối tượng 
                tkDTO = new TaiKhoan_DTO();
                tkDTO.TaiKhoan = txtTaiKhoan.Text;
                tkDTO.MatKhau = txtMatKhau.Text;
                tkDTO.PhanQuyen = CboChucQuyen.Text;
                tkDTO.MaNV = CBoxMaNV.Text;

                if (tkBLL.ThemTaiKhoan(tkDTO) == true)
                {
                    MessageBox.Show("Thêm thành công tài khoản " + txtTaiKhoan.Text.Trim() + " cho nhân viên có mã là " + CBoxMaNV.Text.Trim(), "THÔNG BÁO");
                }
                else
                {
                    MessageBox.Show("Thêm thất bại, tài khoản " + txtTaiKhoan.Text.Trim() + " đã tồn tại!", "THÔNG BÁO");
                }
            }
        
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            tkDTO = new TaiKhoan_DTO();
            tkDTO.TaiKhoan = txtTaiKhoan.Text;
            tkDTO.MatKhau = txtMatKhau.Text;
            tkDTO.PhanQuyen = CboChucQuyen.Text;
            tkDTO.MaNV = CBoxMaNV.Text;


            if (tkBLL.SuaTaiKhoan(tkDTO) == true)
            {
                MessageBox.Show("Sửa thành công", "THÔNG BÁO");
                dgvTaiKhoan.DataSource = tkBLL.LoadTaiKhoan();
            }
            else
            {
                MessageBox.Show("Sửa thất bại, bạn không được sửa tài khoản", "THÔNG BÁO");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            tkDTO = new TaiKhoan_DTO();
            //Kiểm tra có dòng nào được chọn không
            if (dgvTaiKhoan.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("Bạn muốn xoá tài khoản có mã là " + CBoxMaNV.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    tkDTO.TaiKhoan = txtTaiKhoan.Text;
                    if (tkBLL.XoaTaiKhoan(tkDTO) == true)
                    {
                        MessageBox.Show("Xoá thành công", "THÔNG BÁO");
                        dgvTaiKhoan.DataSource = tkBLL.LoadTaiKhoan();
                    }
                    else
                    {
                        MessageBox.Show("Xoá thất bại", "THÔNG BÁO");
                    }
                }
            }
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvTaiKhoan.DataSource = tkBLL.TimTaiKhoan(TxtTimKiem.Text);
        }

        private void CBoxMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtTenNV.Text = CBoxMaNV.SelectedValue.ToString();
        }

        private void txtTaiKhoan_TextChanged (object sender, EventArgs e)
        {

        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void labelTK_Click(object sender, EventArgs e)
        {

        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvTaiKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            txtTaiKhoan.Text = row.Cells["TaiKhoan"].Value.ToString();
            txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
            CboChucQuyen.Text = row.Cells["PhanQuyen"].Value.ToString();
            CBoxMaNV.Text = row.Cells["MaNV"].Value.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void TxtTenNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
