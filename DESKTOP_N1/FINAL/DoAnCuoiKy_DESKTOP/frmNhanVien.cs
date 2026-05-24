using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;


namespace DoAnCuoiKy_DESKTOP
{
    //hello
    public partial class frmNhanVien : Form
    {

        public frmNhanVien()
        {
            InitializeComponent();

        }
        //Tạo các đối tượng từ tầng BLL, DTO
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        NhanVien_DTO nv = null;
        ChucVuNV_BLL cvBLL = new ChucVuNV_BLL();

        List<NhanVien_DTO> lstNV;
        private void Qly_NhanVien_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = nvBLL.LoadNhanVien();
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoResizeColumn(0);
            dataGridView1.AutoResizeColumn(2);
            dataGridView1.AutoResizeColumn(3);
            dataGridView1.AutoResizeColumn(4);
            dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            cboMaCV.DataSource = cvBLL.LoadChucVu();
            cboMaCV.DisplayMember = "MaChucVu";
            cboMaCV.ValueMember = "TenChucVu";
        }

        private void button2_Click(object sender, EventArgs e)//tìm
        {
            string tuKhoa = txt_MaNV_Tim.Text.Trim();

            // Kiểm tra từ khóa tìm kiếm không được để trống
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm", "Lỗi");
                return;
            }

            // Tìm nhân viên
            DataTable dt = nvBLL.TimNhanVien(tuKhoa.ToUpper());

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Tìm thành công " + dt.Rows.Count + " nhân viên", "Thông báo");

                // Cập nhật nguồn dữ liệu của dataGridView1
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên", "Thông báo");
            }
        }

        private void mstxt_SDT_MaskInputRejected_1(object sender, MaskInputRejectedEventArgs e)
        {
            mstxt_SDT.Mask = "000-0000000";
            Control control = (Control)sender;
            if (!Char.IsDigit(control.Text[control.Text.Length - 1]))
            {
                this.errorProvider1.SetError(control, "Đây phải là số xin vui lòng nhập lại");
            }
            else
                this.errorProvider1.Clear();
        }

        private void txt_MaNV_TextChanged_1(object sender, EventArgs e)
        {
            Control control = (Control)sender;

            if (control.Text.Length > 5)
            {
                this.errorProvider3.SetError(control, "Chỉ được nhập tối đa 5 ký tự!");
            }
            else
                this.errorProvider3.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];

                txt_MaNV.Text = row.Cells["MaNV"].Value.ToString();
                txt_TenNV.Text = row.Cells["TenNV"].Value.ToString();
                dtp_NgsinhNV.Text = (row.Cells["NgSinhNV"].Value.ToString());
                cb_GTNV.Text = row.Cells["Gioitinh"].Value.ToString();
                txt_CCCD_CMND.Text = row.Cells["CMND"].Value.ToString();
                txt_Diachi.Text = row.Cells["DiaChi"].Value.ToString();
                mstxt_SDT.Text = row.Cells["SDT"].Value.ToString();
                txtTenCV.Text = row.Cells["MaChucVu"].Value.ToString();
                cboMaCV.Text = row.Cells["MaChucVu"].Value.ToString();
                string chuyendoi = row.Cells["MaChucVu"].Value.ToString();
            }
        }

        private void btn_Tim_MouseHover(object sender, EventArgs e)
        {
            toolTip1.Show("Tìm kiếm dựa trên MÃ NHÂN VIÊN!", btn_Tim);

        }
        private void btn_Them_Click_1(object sender, EventArgs e)
        {
            NhanVien_DTO nv = new NhanVien_DTO();
            nv.MaNV = txt_MaNV.Text;
            nv.TenNV = txt_TenNV.Text;
            nv.NgSinhNV = (dtp_NgsinhNV.Value);
            nv.GioiTinh = cb_GTNV.Text;
            nv.CMND = txt_CCCD_CMND.Text;
            nv.DiaChi = txt_Diachi.Text;
            nv.SDT = mstxt_SDT.Text;
            nv.MaChucVu = cboMaCV.Text;

            if (txt_MaNV.Text == "")
            {
                MessageBox.Show("MÃ NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_MaNV.Focus();
            }
            else if (txt_TenNV.Text == "")
            {
                MessageBox.Show("TÊN NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_TenNV.Focus();
            }
            else if (cb_GTNV.Text == "")
            {
                MessageBox.Show("GIỚI TÍNH NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                cb_GTNV.Focus();
            }
            else if (txt_CCCD_CMND.Text == "")
            {
                MessageBox.Show("CMND/CCCD NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_CCCD_CMND.Focus();

            }
            else if (txt_Diachi.Text == "")
            {
                MessageBox.Show("ĐỊA CHỈ NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_Diachi .Focus();
            }
            else if (mstxt_SDT.Text == "")
            {
                MessageBox.Show("SỐ ĐIỆN THOẠI NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                mstxt_SDT.Focus();
            }
            else if (cboMaCV.Text == "")
            {
                MessageBox.Show("CHỨC VỤ NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
            }
            else if (nvBLL.ThemNhanVien(nv) == true)
            {
                MessageBox.Show("THÊM THÀNH CÔNG NHÂN VIÊN " + txt_MaNV.Text.Trim(), "THÔNG BÁO");
                dataGridView1.DataSource = nvBLL.LoadNhanVien();
            }
            else
            {
                MessageBox.Show("THÊM THẤT BẠI D0 TRÙNG MÃ NHÂN VIÊN", "THÔNG BÁO");
            }
        }

        private void btn_Xoa_Click_2(object sender, EventArgs e)
        {
            nv = new NhanVien_DTO();
            if (dataGridView1.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("BẠN CÓ CHẮC MUỐN XÓA NHÂN VIÊN " + txt_MaNV.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    nv.MaNV = txt_MaNV.Text;

                    if (nvBLL.XoaNhanVien(nv) == true)
                    {
                        dataGridView1.DataSource = typeof(List<NhanVien_DTO>);
                        MessageBox.Show("XÓA THÀNH CÔNG" + txt_MaNV.Text.Trim(), "THÔNG BÁO");
                        dataGridView1.DataSource = nvBLL.LoadNhanVien();
                    }
                    else
                    {
                        MessageBox.Show("XÓA THẤT BẠI DO NHÂN VIÊN " +
                            "\n CÓ RÀNG BUỘC VỚI BẢNG KHÁC", "THÔNG BÁO");
                    }
                }
            }
        }

        private void btn_Sua_Click_1(object sender, EventArgs e)
        {

            //Lấy giá trị từ các control gán vào đối tượng nvDTO
            nv = new NhanVien_DTO();
            nv.MaNV = txt_MaNV.Text;
            nv.TenNV = txt_TenNV.Text;
            nv.NgSinhNV = (dtp_NgsinhNV.Value);
            nv.GioiTinh = cb_GTNV.Text;
            nv.CMND = txt_CCCD_CMND.Text;
            nv.DiaChi = txt_Diachi.Text;
            nv.SDT = mstxt_SDT.Text;
            nv.MaChucVu = cboMaCV.Text;

            if (nvBLL.SuaNhanVien(nv) == true)
            {
                MessageBox.Show("SỬA THÀNH CÔNG", "THÔNG BÁO");
                dataGridView1.DataSource = nvBLL.LoadNhanVien();
            }
            else
            {
                MessageBox.Show("SỬA THẤT BẠI DO NHÂN VIÊN" +
                    "\n KHÔNG TỒN TẠI", "THÔNG BÁO");
            }
        }

        private void btn_Clear_Click_1(object sender, EventArgs e)
        {
            txt_MaNV.Text = "";
            txt_TenNV.Text = "";
            dtp_NgsinhNV.Text = "";
            cb_GTNV.Text = "";
            txt_CCCD_CMND.Text = "";
            txt_Diachi.Text = "";
            mstxt_SDT.Text = "";
            txtTenCV.Text = "";
            cboMaCV.Text = "";
            dataGridView1.DataSource = nvBLL.LoadNhanVien();
        }
        private void txt_MaNV_Tim_Click(object sender, EventArgs e)
        {
            txt_MaNV_Tim.Text = "";
        }

        private void txt_MaNV_Tim_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btn_Tim.PerformClick();
            }
        }

        private void cboMaCV_SelectedValueChanged(object sender, EventArgs e)
        {
            txtTenCV.Text = cboMaCV.SelectedValue.ToString();
        }
    }
}