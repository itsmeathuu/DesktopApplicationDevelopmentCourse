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
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }

        //Tạo các đối tượng từ tầng BLL, DTO
        HoaDon_BLL hdBLL = new HoaDon_BLL();
        HoaDon_DTO hdDTO = null;
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        KhachHang_BLL khBLL = new KhachHang_BLL();

        //Tạo List lưu các đôi tượng HD_DTO
        List<HoaDon_DTO> lstHD;

        //Refresh
        void LoadNew()
        {
            dgvHoaDon.DataSource = lstHD;
            dtpNgay.Value = DateTime.Now;
            txtTongTien.Text = "0";
            nudKhuyenMai.Value = 0;
            nudTriGia.Value = 0;
            txtTimKiem.Text = "";
            txtMaHD.Text = "";
            cboMaKH.Text = "";
            cboMaNV.Text = "";
            txtTenKH.Text = "";
            txtTenNV.Text = "";
            txtGhiChu.Text = "";
        }

        //Load
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            lstHD = hdBLL.LoadHoaDon();
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cboMaKH.DataSource = khBLL.LoadKhachHang();
            cboMaKH.DisplayMember = "MaKH";
            cboMaKH.ValueMember = "TenKH";
            cboMaNV.DataSource = nvBLL.LoadNhanVien();
            cboMaNV.DisplayMember = "MaNV";
            cboMaNV.ValueMember = "TenNV";
            LoadNew();
        }

        //Sửa hoá đơn
        private void btnSua_Click(object sender, EventArgs e)
        {
            //Lấy giá trị từ các control gán vào đối tượng hdDTO
            hdDTO = new HoaDon_DTO();
            hdDTO.MaHD = txtMaHD.Text;
            hdDTO.NgayTaoHD = dtpNgay.Value;
            hdDTO.TriGia = nudTriGia.Value;
            hdDTO.KhuyenMai = nudKhuyenMai.Value;
            hdDTO.TongTien = nudTriGia.Value - nudKhuyenMai.Value;
            hdDTO.GhiChu = txtGhiChu.Text;
            hdDTO.MaKH = cboMaKH.Text;
            hdDTO.MaNV = cboMaNV.Text;

            //Gọi nghiệp vụ sửa HoaDon
            //Kiểm tra đã sửa HD vào CSDL hay chưa
            if (hdBLL.SuaHoaDon(hdDTO) == true)//Đã sửa thành công trong DB
            {
                //Chọn ra phần tử trong lstHD được thay đổi
                //Xử lý trên giao diện cho người dùng nhìn thấy => Hạn chế được việc loadform, phải kết nối CSDL nhiều lần
                HoaDon_DTO updateHD = lstHD.Single(hd => hd.MaHD == hdDTO.MaHD);
                updateHD.NgayTaoHD = hdDTO.NgayTaoHD;
                updateHD.TriGia = hdDTO.TriGia;
                updateHD.KhuyenMai = hdDTO.KhuyenMai;
                updateHD.TongTien = hdDTO.TriGia - hdDTO.KhuyenMai;
                updateHD.GhiChu = hdDTO.GhiChu;
                updateHD.MaKH = hdDTO.MaKH;
                updateHD.MaNV = hdDTO.MaNV;
                dgvHoaDon.DataSource = typeof(List<HoaDon_DTO>);
                dgvHoaDon.DataSource = lstHD;
                MessageBox.Show("Sửa thành công", "THÔNG BÁO");
                txtTongTien.Text = updateHD.TongTien.ToString();
            }
            else
            {
                MessageBox.Show("Sửa thất bại, bạn không được sửa MaHD", "THÔNG BÁO");
            }
        }


        //Xoá hoá đơn
        private void btnXoa_Click(object sender, EventArgs e)
        {
            hdDTO = new HoaDon_DTO();
            //Kiểm tra có dòng nào được chọn không
            if (dgvHoaDon.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("Bạn muốn xoá hoá đơn có mã hoá đơn là " + txtMaHD.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    hdDTO.MaHD = txtMaHD.Text;
                    //Gọi nghiệp vụ xoá HoaDon
                    //Kiểm tra đã xoá HD vào CSDL hay chưa
                    if (hdBLL.XoaHoaDon(hdDTO) == true)//Đã thay đổi trong CSDL
                    {
                        //Chọn ra phần tử trong lstHD được xoá
                        //Xử lý trên giao diện cho người dùng nhìn thấy => Hạn chế được việc loadform, phải kết nối CSDL nhiều lần
                        HoaDon_DTO hdXoa = lstHD.Single(ct => ct.MaHD == hdDTO.MaHD);
                        lstHD.Remove(hdXoa);
                        dgvHoaDon.DataSource = typeof(List<HoaDon_DTO>);
                        dgvHoaDon.DataSource = lstHD;
                        MessageBox.Show("Xoá hoá đơn thành công", "THÔNG BÁO");
                    }
                    else
                    {
                        MessageBox.Show("Xoá hoá đơn thất bại, hãy kiểm tra 1 trong 2 trường hợp sau:\n1.Hoá đơn đang có sản phẩm, hãy xoá hết sản phẩm thuộc hoá đơn này trước!\n2.Hoá đơn này có đổi trả, bạn hãy xoá dữ liệu của hoá đơn này bên Phiếu đổi trả trước!", "THÔNG BÁO");
                    }
                }
            }
        }

        //Hiển thị thông tin hoá đơn khi click vào dgvHoaDon
        private void dgvHoaDon_Click(object sender, EventArgs e)
        {
            //Kiểm tra có dòng nào được chọn không
            if (dgvHoaDon.SelectedRows != null)
            {
                //Load dữ liệu từ dòng được chọn trong dgv vào các control
                DataGridViewRow dr = dgvHoaDon.SelectedRows[0];
                txtMaHD.Text = dr.Cells["MaHD"].Value.ToString();
                dtpNgay.Text = dr.Cells["NgayTaoHD"].Value.ToString();
                nudTriGia.Text = dr.Cells["TriGia"].Value.ToString();
                nudKhuyenMai.Text = dr.Cells["KhuyenMai"].Value.ToString();
                txtTongTien.Text = dr.Cells["TongTien"].Value.ToString();
                txtGhiChu.Text = dr.Cells["GhiChu"].Value.ToString();
                cboMaKH.Text = dr.Cells["MaKH"].Value.ToString();
                cboMaNV.Text = dr.Cells["MaNV"].Value.ToString();
            }
        }

        //Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvHoaDon.DataSource = hdBLL.TimHoaDon(txtTimKiem.Text);
        }

        //Refresh
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadNew();
        }

        //Thay đổi txtTenKH tự động theo cboMaKH
        private void cboMaKH_SelectedValueChanged_1(object sender, EventArgs e)
        {
            txtTenKH.Text = cboMaKH.SelectedValue.ToString();
        }

        //Thay đổi txtTenNV tự động theo cboMaNV
        private void cboMaNV_SelectedValueChanged_1(object sender, EventArgs e)
        {
            txtTenNV.Text = cboMaNV.SelectedValue.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
