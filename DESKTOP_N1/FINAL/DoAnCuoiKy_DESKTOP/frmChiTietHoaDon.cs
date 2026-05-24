using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmChiTietHoaDon : Form
    {
        public frmChiTietHoaDon()
        {
            InitializeComponent();
        }

        string PhanQuyen = "";
        public frmChiTietHoaDon(string PhanQuyen)
        {
            InitializeComponent();
            this.PhanQuyen = PhanQuyen;
        }

        //Refresh
        void LoadNew()
        {
            dgvChiTietHD.DataSource = lstCTHD;
            txtMaHD.Text = "";
            cboMaKH.Text = "";
            txtTenKH.Text = "";
            cboMaNV.Text = "";
            txtTenNV.Text = "";
            txtGhiChu.Text = "";
            cboMaSP.Text = "";
            txtTenSP.Text = "";
            txtMauSac.Text = "";
            txtSize.Text = "";
            txtDonGia.Text = "0";
            txtTongTien.Text = "0";
            dtpNgay.Value = DateTime.Now;
            txtTongTien.Text = "0";
            txtTongGia.Text = "0";
            txtTriGia.Text = "0";
            txtTimKiem.Text = "";
            nudKhuyenMai.Value = 0;
            nudSoLuong.Value = 0;
        }

        //Tạo các đối tượng từ tầng BLL, DTO
        ChiTietHoaDon_BLL cthdBLL = new ChiTietHoaDon_BLL();
        ChiTietHoaDon_DTO cthdDTO = null;
        HoaDon_BLL hdBLL = new HoaDon_BLL();
        HoaDon_DTO hdDTO = null;
        NhanVien_BLL nvBLL = new NhanVien_BLL();
        KhachHang_BLL khBLL = new KhachHang_BLL();
        SanPham_BLL spBLL = new SanPham_BLL();

        //List lưu trữ các đối tượng CTHD_DTO
        List<ChiTietHoaDon_DTO> lstCTHD;

        //Load
        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            lstCTHD = cthdBLL.LoadChiTietHoaDon();           
            dgvChiTietHD.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvChiTietHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cboMaKH.DataSource = khBLL.LoadKhachHang();
            cboMaKH.DisplayMember = "MaKH";
            cboMaKH.ValueMember = "TenKH";
            cboMaNV.DataSource = nvBLL.LoadNhanVien();
            cboMaNV.DisplayMember = "MaNV";
            cboMaNV.ValueMember = "TenNV";
            cboMaSP.DataSource = spBLL.LoadSanPham();
            cboMaSP.DisplayMember = "MaSP";
            cboMaSP.ValueMember = "SoLuong";
            LoadNew();
            if (PhanQuyen == "user")
            {
                btnXemHistory.Hide();
            }
        }

        //Thêm hoá đơn ban đầu, các control Trị giá, Khuyến mãi, Tổng Tiền tự động bằng 0.
        private void btnThemHD_Click(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "")
            {
                MessageBox.Show("Bạn cần phải nhập Mã hoá đơn!", "THÔNG BÁO");
                txtMaHD.Focus();
            }
            else if (cboMaKH.Text == "")
            {
                MessageBox.Show("Bạn cần phải chọn khách hàng!", "THÔNG BÁO");
                cboMaKH.Focus();
            }
            else if (cboMaNV.Text == "")
            {
                MessageBox.Show("Bạn cần phải chọn nhân viên!", "THÔNG BÁO");
                cboMaNV.Focus();
            }
            else
            {
                //Lấy giá trị từ các control gán vào đối tượng hdDTO
                hdDTO = new HoaDon_DTO();
                hdDTO.MaHD = txtMaHD.Text;
                hdDTO.NgayTaoHD = dtpNgay.Value;
                hdDTO.TriGia = decimal.Parse(txtTriGia.Text);
                hdDTO.KhuyenMai = nudKhuyenMai.Value;
                hdDTO.TongTien = decimal.Parse(txtTongTien.Text);
                hdDTO.GhiChu = txtGhiChu.Text;
                hdDTO.MaKH = cboMaKH.Text;
                hdDTO.MaNV = cboMaNV.Text;

                //Gọi nghiệp vụ thêm HoaDon
                //Kiểm tra đã thêm HD vào CSDL hay chưa
                if (hdBLL.ThemHoaDon(hdDTO) == true)
                {
                    MessageBox.Show("Thêm thành công hoá đơn có mã " + txtMaHD.Text.Trim(), "THÔNG BÁO");
                }
                else
                {
                    MessageBox.Show("Thêm thất bại, mã hoá đơn " + txtMaHD.Text.Trim() + " đã tồn tại!", "THÔNG BÁO");
                }
            }
        }

        //Thêm sản phẩm vào hoá đơn / thêm chi tiết HD
        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (cboMaSP.Text == "")
            {
                MessageBox.Show("Bạn cần phải chọn sản phẩm!", "THÔNG BÁO");
                cboMaSP.Focus();
            }
            else if (nudSoLuong.Value == 0)
            {
                MessageBox.Show("Bạn cần phải nhập số lượng sản phẩm!", "THÔNG BÁO");
                nudSoLuong.Focus();
            }
            else if (int.Parse(nudSoLuong.Value.ToString()) > int.Parse(cboMaSP.SelectedValue.ToString()))
            {
                MessageBox.Show("Cửa hàng đang có số lượng sản phẩm ít hơn số lượng bạn nhập!", "THÔNG BÁO");
                nudSoLuong.Focus();
            }
            else
            {
                //Lấy giá trị từ các control gán vào đối tượng cthdDTO
                cthdDTO = new ChiTietHoaDon_DTO();
                cthdDTO.MaHD = txtMaHD.Text;
                cthdDTO.MaSP = cboMaSP.Text;
                cthdDTO.SoLuongMua = int.Parse(nudSoLuong.Value.ToString());
                cthdDTO.DonGia = decimal.Parse(txtDonGia.Text);
                cthdDTO.TongGia = nudSoLuong.Value * decimal.Parse(txtDonGia.Text);//Tính tự động Tổng Giá

                //Gọi nghiệp vụ thêm CTHoaDon
                //Kiểm tra đã thêm CTHD vào CSDL hay chưa
                if (cthdBLL.ThemChiTietHoaDon(cthdDTO) == true)
                {
                    dgvChiTietHD.DataSource = typeof(List<ChiTietHoaDon_DTO>);
                    lstCTHD.Add(cthdDTO);
                    dgvChiTietHD.DataSource = lstCTHD;
                    MessageBox.Show("Thêm thành công sản phẩm có mã " + cboMaSP.Text.Trim() + " vào hoá đơn có mã " + txtMaHD.Text.Trim(), "THÔNG BÁO");
                    txtTriGia.Text = hdBLL.TinhTong(txtMaHD.Text).ToString();//Tính tự động Trị giá hoá đơn(tổng tiền các sản phẩm) khi thêm mới sản phẩm vào hoá đơn.
                    txtTongTien.Text = (decimal.Parse(txtTriGia.Text) - nudKhuyenMai.Value).ToString();//Tính tự động Tổng tiền của hoá đơn (đã trừ Khuyến mãi)
                }
                else
                {
                    MessageBox.Show("Thêm sản phẩm thất bại, bạn có thể gặp 1 trong 2 lỗi sau: \n1.Sản phẩm đã tồn tại trong hoá đơn này, hãy thay đổi số lượng thay vì thêm mới! \n2.Mã hoá đơn không tồn tại! ", "THÔNG BÁO");
                }
            }          
        }


        //Sửa thông tin sản phẩm trong hoá đơn
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (nudSoLuong.Value == 0)
            {
                MessageBox.Show("Bạn cần phải nhập số lượng sản phẩm!", "THÔNG BÁO");
                nudSoLuong.Focus();
            }
            else if (int.Parse(nudSoLuong.Value.ToString()) > int.Parse(cboMaSP.SelectedValue.ToString()))
            {
                MessageBox.Show("Cửa hàng đang có số lượng sản phẩm ít hơn số lượng bạn nhập!", "THÔNG BÁO");
                nudSoLuong.Focus();
            }
            else
            {
                //Lấy giá trị từ các control gán vào đối tượng cthdDTO
                cthdDTO = new ChiTietHoaDon_DTO();
                cthdDTO.MaHD = txtMaHD.Text;
                cthdDTO.MaSP = cboMaSP.Text;
                cthdDTO.SoLuongMua = int.Parse(nudSoLuong.Value.ToString());
                cthdDTO.DonGia = decimal.Parse(txtDonGia.Text);
                cthdDTO.TongGia = nudSoLuong.Value * decimal.Parse(txtDonGia.Text);

                //Gọi nghiệp vụ sửa CTHoaDon
                //Kiểm tra đã sửa CTHD vào CSDL hay chưa, chỉ được sửa số lượng SP.
                if (cthdBLL.SuaChiTietHoaDon(cthdDTO) == true)//Đã thay đổi trong CSDL
                {
                    //Chọn ra phần tử trong lstview được thay đổi
                    //Xử lý trên giao diện cho người dùng nhìn thấy => Hạn chế được việc loadform, phải kết nối CSDL nhiều lần
                    ChiTietHoaDon_DTO cthdUpdate = lstCTHD.Single(ct => ct.MaHD == cthdDTO.MaHD && ct.MaSP == cthdDTO.MaSP);
                    cthdUpdate.SoLuongMua = cthdDTO.SoLuongMua;
                    cthdUpdate.TongGia = cthdDTO.TongGia;
                    dgvChiTietHD.DataSource = typeof(List<ChiTietHoaDon_DTO>);
                    dgvChiTietHD.DataSource = lstCTHD;
                    MessageBox.Show("Sửa thành công", "THÔNG BÁO");
                    txtTriGia.Text = hdBLL.TinhTong(txtMaHD.Text).ToString();//Tự động thay đổi Trị giá hoá đơn
                    txtTongTien.Text = (decimal.Parse(txtTriGia.Text) - nudKhuyenMai.Value).ToString();//Tự động tính Tổng tiền của hoá đơn
                }
                else
                {
                    MessageBox.Show("Sửa thất bại, không tồn tại sản phẩm trong hoá đơn!", "THÔNG BÁO");
                }
            }           
        }

        //Xoá sản phẩm trong hoá đơn / Xoá chi tiết hoá đơn
        private void btnXoa_Click(object sender, EventArgs e)
        {
            cthdDTO = new ChiTietHoaDon_DTO();
            //Kiểm tra có dòng nào được chọn không
            if (dgvChiTietHD.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("Bạn muốn xoá sản phẩm có mã là " + cboMaSP.Text.Trim() + " trong hoá đơn có mã " + txtMaHD.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    cthdDTO.MaHD = txtMaHD.Text;
                    cthdDTO.MaSP = cboMaSP.Text;
                    //Gọi nghiệp vụ xoá CTHoaDon
                    //Kiểm tra đã xoá CTHD vào CSDL hay chưa
                    if (cthdBLL.XoaChiTietHoaDon(cthdDTO) == true)
                    {
                        ChiTietHoaDon_DTO cthdXoa = lstCTHD.Single(ct => ct.MaHD == cthdDTO.MaHD && ct.MaSP == cthdDTO.MaSP);
                        dgvChiTietHD.DataSource = typeof(List<ChiTietHoaDon_DTO>);
                        lstCTHD.Remove(cthdXoa);
                        dgvChiTietHD.DataSource = lstCTHD;
                        MessageBox.Show("Xoá sản phẩm thành công", "THÔNG BÁO");
                        txtTriGia.Text = hdBLL.TinhTong(txtMaHD.Text).ToString();
                        txtTongTien.Text = (decimal.Parse(txtTriGia.Text) - nudKhuyenMai.Value).ToString();
                        if(decimal.Parse(txtTongTien.Text)<0) txtTongTien.Text ="0";
                    }
                    else
                    {
                        MessageBox.Show("Xoá sản phẩm thất bại", "THÔNG BÁO");
                    }
                }
            }
        }

        //Hiển thị thông tin tất cả khi click vào dòng dữ liệu trong dgvChiTietHD
        private void dgvChiTietHD_Click(object sender, EventArgs e)
        {
           
            //Kiểm tra có dòng nào được chọn không
            if (dgvChiTietHD.SelectedRows != null)
            {
                //Load dữ liệu từ dòng được chọn trong dgv vào các control thông tin sản phẩm
                DataGridViewRow dr = dgvChiTietHD.SelectedRows[0];
                txtMaHD.Text = dr.Cells["MaHD"].Value.ToString();
                cboMaSP.Text = dr.Cells["MaSP"].Value.ToString();
                nudSoLuong.Text = dr.Cells["SoLuongMua"].Value.ToString();
                txtDonGia.Text = dr.Cells["DonGia"].Value.ToString();
                txtTongGia.Text = dr.Cells["TongGia"].Value.ToString();

                //Sử dụng LinQ để load dữ liệu vào các control thông tin hoá đơn
                List<HoaDon_DTO> lstHD = new List<HoaDon_DTO>();
                lstHD = hdBLL.LoadHoaDon();
                var result = lstHD.Where(hd => hd.MaHD == txtMaHD.Text).FirstOrDefault();
                if(result != null)
                {
                    dtpNgay.Text = result.NgayTaoHD.ToString();
                    txtTriGia.Text = result.TriGia.ToString();
                    nudKhuyenMai.Text = result.KhuyenMai.ToString();
                    txtGhiChu.Text = result.GhiChu.ToString();
                    txtTongTien.Text = result.TongTien.ToString();
                    cboMaKH.Text = result.MaKH;
                    cboMaNV.Text = result.MaNV;                 
                }            
            }
        }

        //Thay đổi txtTenKH tự động theo cboMaKH
        private void cboMaKH_SelectedValueChanged(object sender, EventArgs e)
        {
            txtTenKH.Text = cboMaKH.SelectedValue.ToString();
        }

        //Thay đổi txtTenNV tự động theo cboMaNV
        private void cboMaNV_SelectedValueChanged(object sender, EventArgs e)
        {
            txtTenNV.Text = cboMaNV.SelectedValue.ToString();
        }

        //Xem lịch sử hoá đơn
        private void btnXemHistory_Click(object sender, EventArgs e)
        {
            frmHoaDon frmLSHoaDon = new frmHoaDon();
            frmLSHoaDon.Show();
        }

        //Refresh
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadNew();
        }

        //Hiển thị thông tin chi tiết của sản phẩm
        private void cboMaSP_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dtSP = new DataTable();
            dtSP = spBLL.LoadSanPham();
            for (int i = 0; i < dtSP.Rows.Count; i++)
            {
                if (cboMaSP.Text == dtSP.Rows[i]["MaSP"].ToString())
                {
                    txtTenSP.Text = dtSP.Rows[i]["TenSP"].ToString();
                    txtMauSac.Text = dtSP.Rows[i]["MauSac"].ToString();
                    txtSize.Text = dtSP.Rows[i]["Size"].ToString();
                    txtDonGia.Text = dtSP.Rows[i]["GiaBan"].ToString();
                }
            }
        }

        //Chức năng tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvChiTietHD.DataSource = cthdBLL.TimChiTietHoaDon(txtTimKiem.Text);
        }

        //Số lượng thay đổi => Thành tiền thay đổi
        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {
            txtTongGia.Text = (nudSoLuong.Value * decimal.Parse(txtDonGia.Text)).ToString();
        }

        //Khuyến mãi thay đổi => Tổng tiền thay đổi
        private void nudKhuyenMai_ValueChanged(object sender, EventArgs e)
        {
            txtTongTien.Text = (decimal.Parse(txtTriGia.Text) - nudKhuyenMai.Value).ToString();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            //Lưu thông tin hoá đơn sau khi đã thêm/xoá/sửa một số sản phẩm
            //Lấy giá trị từ các control gán vào đối tượng hdDTO
            hdDTO = new HoaDon_DTO();
            hdDTO.MaHD = txtMaHD.Text;
            hdDTO.NgayTaoHD = dtpNgay.Value;
            hdDTO.TriGia = decimal.Parse(txtTriGia.Text);
            hdDTO.KhuyenMai = decimal.Parse(nudKhuyenMai.Text);
            hdDTO.TongTien = decimal.Parse(txtTongTien.Text);
            hdDTO.GhiChu = txtGhiChu.Text;
            hdDTO.MaKH = cboMaKH.Text;
            hdDTO.MaNV = cboMaNV.Text;
            //Gọi nghiệp vụ Sửa/Lưu HoaDon
            //Kiểm tra đã lưu HD vào CSDL hay chưa
            if (hdBLL.SuaHoaDon(hdDTO) == true)
            {
                MessageBox.Show("Hoá đơn đã được lưu lại, vui lòng chờ in hoá đơn!", "THÔNG BÁO");
            }
            else
            {
                MessageBox.Show("Hoá đơn chưa được lưu, hãy kiểm tra lại thông tin!", "THÔNG BÁO");
            }
            //Tiến hành in hoá đơn
            // Lấy dữ liệu từ cơ sở dữ liệu
            DataTable invoiceData = cthdBLL.InHoaDon(txtMaHD.Text);

            // Tạo PrintDocument
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += (s, ev) => printDocument1_PrintPage(s, ev, invoiceData);

            // Thiết lập kích thước trang in
            PaperSize paperSize = new PaperSize("Custom Size", 500, 600); 
            printDocument.DefaultPageSettings.PaperSize = paperSize;

            // Hiển thị PrintPreviewDialog
            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e, DataTable invoiceData)
        {
            Graphics graphics = e.Graphics;
            Font fontNameShop = new Font("Helvetica", 15);
            Font font = new Font("Arial", 12);
            Brush blackBrush = Brushes.Black; // Đối tượng Brush đen
            Brush redBrush = Brushes.Red; // Đối tượng Brush đỏ

            int startX = 10;
            int startY = 10;
            int offset = 20;

            // Vẽ tiêu đề
            graphics.DrawString("SHOP THỜI TRANG THIÊN ĐƯỜNG", fontNameShop, redBrush, new PointF(startX, startY));
            startY += offset * 2;
            graphics.DrawString("HOÁ ĐƠN BÁN HÀNG", font, blackBrush, new PointF(startX, startY));
            startY += offset;
            graphics.DrawString("----------------------", font, redBrush, new PointF(startX, startY));
            startY += offset;

            // Vẽ thông tin hoá đơn
            string MaHD = txtMaHD.Text;
            string line = $"Mã hoá đơn: {MaHD}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string NgayTaoHD = dtpNgay.Value.ToString();
            line = $"Ngày tạo hoá đơn: {NgayTaoHD}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string TenKH = txtTenKH.Text;
            line = $"Tên khách hàng: {TenKH}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset*2;

            graphics.DrawString("CHI TIẾT HOÁ ĐƠN", font, blackBrush, new PointF(startX, startY));
            startY += offset;

            line = $"Tên sản phẩm:\t\t Số lượng:\t Đơn giá:";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            foreach (DataRow row in invoiceData.Rows)
            {
                string productName = row["TenSP"].ToString();
                int quantity = Convert.ToInt32(row["SoLuongMua"]);
                decimal unitPrice = Convert.ToDecimal(row["GiaBan"]);
                line = $"{productName}";
                graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
                line = $"{quantity}";
                graphics.DrawString(line, font, blackBrush, new PointF(240, startY));
                line = $"{unitPrice}VNĐ";
                graphics.DrawString(line, font, blackBrush, new PointF(350, startY));
                startY += offset;
            }
            graphics.DrawString("----------------------", font, redBrush, new PointF(startX, startY));
            startY += offset;

            string TriGia = txtTriGia.Text;
            line = $"Trị giá hoá đơn: {TriGia}VNĐ";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string KhuyenMai = nudKhuyenMai.Text;
            line = $"Khuyến mãi: {KhuyenMai}VNĐ";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string TongTien = txtTongTien.Text;
            line = $"Tổng tiền: {TongTien}VNĐ";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;
        }
    }
}
