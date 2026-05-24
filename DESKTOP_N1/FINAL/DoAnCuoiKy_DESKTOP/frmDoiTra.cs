using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BLL;
using System.Data.SqlClient;
using System.Drawing.Printing;
//using DAL;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmDoiTra : Form
    {
        public frmDoiTra()
        {
            InitializeComponent();
        }
        //Tạo các đối tượng từ tầng BLL, DTO
        PhieuDoiTra_BLL pdtBLL = new PhieuDoiTra_BLL();
        PhieuDoiTra_DTO pdt = null;

        List<PhieuDoiTra_DTO> lstPDT;

        private void textBox8_Click(object sender, EventArgs e)
        {
            txt_LyDoDoiTra.Text = "";
        }

        private void textBox7_Click(object sender, EventArgs e)
        {
            txt_YeuCauDoiTra.Text = "";
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;

            if (control.Text.Length > 5)
            {
                this.errorProvider1.SetError(control, "Chỉ được nhập tối đa 5 ký tự!");
            }
            else
                this.errorProvider1.Clear();
        }

        private void frmDoiTra_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = pdtBLL.LoadPhieuDoiTra();

            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoResizeColumn(0);
            dataGridView1.AutoResizeColumn(2);
            dataGridView1.AutoResizeColumn(3);
            dataGridView1.AutoResizeColumn(4);
            dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
       
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];

                txt_MaPDT.Text = row.Cells["MaPDT"].Value.ToString();
                txt_MaHD.Text = row.Cells["MaHD"].Value.ToString();
                dtp_NgLap.Text = (row.Cells["NgLap"].Value.ToString());
                txt_MaSP.Text = row.Cells["MaSP"].Value.ToString();
                txt_MaNV.Text = row.Cells["MaNV"].Value.ToString();
                nud_SoLuongDoi.Text = row.Cells["SoLuongDoi"].Value.ToString();
                txt_LyDoDoiTra.Text = row.Cells["LyDoDoiTra"].Value.ToString();
                nud_TongTien.Text = row.Cells["TongTien"].Value.ToString();
                txt_YeuCauDoiTra.Text = row.Cells["YeuCauDoiTra"].Value.ToString();

            }
        }


        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            pdt = new PhieuDoiTra_DTO();
            if (dataGridView1.SelectedRows != null)
            {
                DialogResult kq = MessageBox.Show("BẠN CÓ CHẮC MUỐN XÓA NHÂN VIÊN " + txt_MaPDT.Text.Trim() + "?", "THÔNG BÁO", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (kq == DialogResult.OK)
                {
                    pdt.MaPDT = txt_MaPDT.Text;

                    if (pdtBLL.XoaPhieuDoiTra(pdt) == true)
                    {
                        dataGridView1.DataSource = typeof(List<PhieuDoiTra_DTO>);
                        MessageBox.Show("XÓA THÀNH CÔNG" + txt_MaPDT.Text.Trim(), "THÔNG BÁO");
                        dataGridView1.DataSource = pdtBLL.LoadPhieuDoiTra();
                    }
                    else
                    {
                        MessageBox.Show("XÓA THẤT BẠI", "THÔNG BÁO");
                    }
                }
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txt_MaPDT.Text = "";
            txt_MaHD.Text = "";
            dtp_NgLap.Text = "";
            txt_MaSP.Text = "";
            txt_MaNV.Text = "";
            nud_SoLuongDoi.Text = "";
            txt_LyDoDoiTra.Text = "";
            nud_TongTien.Text = "";
            txt_YeuCauDoiTra.Text = "";
            dataGridView1.DataSource = pdtBLL.LoadPhieuDoiTra();
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            PhieuDoiTra_DTO pdt = new PhieuDoiTra_DTO();
            pdt.MaPDT = txt_MaPDT.Text;
            pdt.MaHD = txt_MaHD.Text;
            pdt.NgLap = (dtp_NgLap.Value);
            pdt.MaSP = txt_MaSP.Text;
            pdt.MaNV = txt_MaNV.Text;
            pdt.SoLuongDoi = (int)nud_SoLuongDoi.Value; //int 
            pdt.LyDoDoiTra = txt_LyDoDoiTra.Text;

            pdt.TongTien = nud_TongTien.Value; //decimal
            pdt.YeuCauDoiTra = txt_YeuCauDoiTra.Text;

            if (pdtBLL.SuaPhieuDoiTra(pdt) == true)
            {
                MessageBox.Show("SỬA THÀNH CÔNG PHIẾU ĐỔI TRẢ " + txt_MaPDT.Text.Trim(), "THÔNG BÁO");
                dataGridView1.DataSource = pdtBLL.LoadPhieuDoiTra();
            }
            else
            {
                MessageBox.Show("SỬA THẤT BẠI DO MÃ PHIẾU ĐỔI TRẢ KHÔNG TỒN TẠI", "THÔNG BÁO");
            }
        }
        private void btn_Them_Click(object sender, EventArgs e)
        {

            PhieuDoiTra_DTO pdt = new PhieuDoiTra_DTO();
            pdt.MaPDT = txt_MaPDT.Text;
            pdt.MaHD = txt_MaHD.Text;
            pdt.NgLap = (dtp_NgLap.Value);
            pdt.MaSP = txt_MaSP.Text;
            pdt.MaNV = txt_MaNV.Text;
            pdt.SoLuongDoi = (int)nud_SoLuongDoi.Value; //int 
            pdt.LyDoDoiTra = txt_LyDoDoiTra.Text;

            pdt.TongTien = nud_TongTien.Value; //decimal
            pdt.YeuCauDoiTra = txt_YeuCauDoiTra.Text;


            if (txt_MaPDT.Text == "")
            {
                MessageBox.Show("MÃ PHIẾU ĐỔI TRẢ CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_MaPDT.Focus();
            }
            else if (txt_MaHD.Text == "")
            {
                MessageBox.Show("MÃ HÓA ĐƠN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_MaHD.Focus();
            }
            else if (txt_MaSP.Text == "")
            {
                MessageBox.Show("MÃ SẢN PHẨM CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_MaSP.Focus();
            }
            else if (txt_MaNV.Text == "")
             {
                 MessageBox.Show("MÃ NHÂN VIÊN CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_MaNV.Focus();
             }
            else if (nud_SoLuongDoi.Text == "")
            {
                MessageBox.Show("SỐ LƯỢNG ĐỔI CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                nud_SoLuongDoi.Focus();
            }
            else if (txt_LyDoDoiTra.Text == "")
            {
                MessageBox.Show("LÍ DO ĐỔI TRẢ CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_LyDoDoiTra.Focus();
            }
            else if (txt_YeuCauDoiTra.Text == "")
            {
                MessageBox.Show("YÊU CẦU ĐỔI TRẢ CÒN ĐANG TRỐNG ", "THÔNG BÁO");
                txt_YeuCauDoiTra.Focus();
            }
            else if (pdtBLL.ThemPhieuDoiTra(pdt) == true)
            {
                MessageBox.Show("THÊM THÀNH CÔNG PHIẾU ĐỔI TRẢ " + txt_MaPDT.Text.Trim(), "THÔNG BÁO");
                dataGridView1.DataSource = pdtBLL.LoadPhieuDoiTra();
            }
            else
            {
                MessageBox.Show("THÊM THẤT BẠI D0 TRÙNG MÃ PHIẾU ĐỔI TRẢ", "THÔNG BÁO");
            }
        }

        private void btn_Tim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txt_MaPDT_Tim.Text.Trim();

            // Kiểm tra từ khóa tìm kiếm không được để trống
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm", "Lỗi");
                return;
            }

            // Tìm nhân viên
            DataTable dt = pdtBLL.TimPhieuDoiTra(tuKhoa);

            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Tìm thành công " + dt.Rows.Count + " phiếu đổi trả", "Thông báo");

                // Cập nhật nguồn dữ liệu của dataGridView1
                dataGridView1.DataSource = dt;
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên", "Thông báo");
            }
        }

        private void txt_MaPDT_Tim_Click(object sender, EventArgs e)
        {
            txt_MaPDT_Tim.Text = "";
        }

        private void txt_MaPDT_Tim_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                button6.PerformClick();
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            //Tiến hành in hoá đơn
            // Lấy dữ liệu từ cơ sở dữ liệu
            DataTable PDTData = pdtBLL.InPhieuDoiTra(txt_MaPDT.Text);

            // Tạo PrintDocument
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += (s, ev) => printDocument1_PrintPage(s, ev, PDTData);

            // Thiết lập kích thước trang in
            PaperSize paperSize = new PaperSize("Custom Size", 800, 900);
            printDocument.DefaultPageSettings.PaperSize = paperSize;

            // Hiển thị PrintPreviewDialog
            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e, DataTable PDTData)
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
            graphics.DrawString("PHIẾU ĐỔI TRẢ", font, blackBrush, new PointF(startX, startY));
            startY += offset;
            graphics.DrawString("----------------------", font, redBrush, new PointF(startX, startY));
            startY += offset;

            // Vẽ thông tin hoá đơn
            string MaPDT = txt_MaPDT.Text;
            string line = $"Mã phiếu đổi trả: {MaPDT}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string NgayTaoPDT = dtp_NgLap.Value.ToString();
            line = $"Ngày tạo phiếu đổi trả: {NgayTaoPDT}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            foreach (DataRow row in PDTData.Rows)
            {
                string TenKhachHang = row["TenKH"].ToString();
                string TenNhanVien = row["TenNV"].ToString();
                string TenSanPham = row["TenSP"].ToString();
                line = $"Tên khách hàng:{TenKhachHang}";
                graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
                startY += offset;
                line = $"Tên nhân viên lập:{TenNhanVien}";
                graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
                startY += offset;
                line = $"Tên sản phẩm đổi trả:{TenSanPham}";
                graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
                startY += offset;
            }

            int SoLuongDoiTra = int.Parse(nud_SoLuongDoi.Value.ToString());
            line = $"Số lượng đổi: {SoLuongDoiTra}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            decimal TongTien = nud_TongTien.Value;
            line = $"Tổng tiền: {TongTien}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string LyDo = txt_LyDoDoiTra.Text;
            line = $"Lý do đổi trả: {LyDo}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset;

            string YeuCau = txt_YeuCauDoiTra.Text;
            line = $"Yêu cầu đổi trả: {YeuCau}";
            graphics.DrawString(line, font, blackBrush, new PointF(startX, startY));
            startY += offset ;

            graphics.DrawString("----------------------", font, redBrush, new PointF(startX, startY));
            startY += offset;

        }
    }
}
