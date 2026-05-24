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
    public partial class frmPhieuXuat : Form
    {
        PhieuXuat_BLL bLLPX = new PhieuXuat_BLL();
        PhieuXuat_DTO px = null;
        ChiTietPhieuXuat_BLL bLLCTPX = new ChiTietPhieuXuat_BLL();
        ChiTietPhieuXuat_DTO ctpx = null;
        public frmPhieuXuat()
        {
            InitializeComponent();
        }

        private void frmPhieuXuat_Load(object sender, EventArgs e)
        {
            dgvPX.DataSource = bLLPX.SelectPhieuXuat();
            dgvPX.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCTPX.DataSource = bLLCTPX.SelectChiTietPX();
            dgvCTPX.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPX.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            try
            {
                dgvCTPX.DataSource = bLLCTPX.SelectChiTietPX();
                dgvCTPX.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch
            {
                Console.Write(" Error ");
            }

        }

        //Tạo PX
        private void btnTao_Click(object sender, EventArgs e)
        {
            if (this.txtMaXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã xuất ", "Thông Báo Lỗi!");
                txtMaXuat.Focus();
            }
            else
           if (this.txtTongGT.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tổng giá trị xuất ", "Thông Báo Lỗi!");
                txtTongGT.Focus();
            }
            else
                try
                {

                    string maxuat = txtMaXuat.Text;
                    DateTime ngayxuat = dtpNgayXuat.Value;
                    decimal tonggtr = decimal.Parse(txtTongGT.Text);
                    PhieuXuat_DTO px = new PhieuXuat_DTO(maxuat, ngayxuat, tonggtr);
                    PhieuXuat_BLL.InsertPhieuXuat(px);
                    MessageBox.Show(" Bạn đã thêm thành công phiếu xuất " + txtMaXuat.Text, " Thông báo");
                    dgvPX.DataSource = bLLPX.SelectPhieuXuat();
                    txtMaXuat.Text = " ";
                    txtTongGT.Text = " ";


                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Mã xuất " + txtMaXuat.Text + "đã tồn tại. Vui lòng điền mã xuất mới", "Thông Báo Lỗi!");
                }
        }
        //Sửa PX
        private void btnSua_Click(object sender, EventArgs e)
        {

            if (this.txtMaXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã xuất ", "Thông Báo Lỗi!");
                txtMaXuat.Focus();
            }
            else
           if (this.txtTongGT.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tổng giá trị xuất ", "Thông Báo Lỗi!");
                txtTongGT.Focus();
            }
            else

            {
                string maxuat = txtMaXuat.Text;
                DateTime ngayxuat = dtpNgayXuat.Value;
                decimal tonggtr = decimal.Parse(txtTongGT.Text);
                PhieuXuat_DTO px = new PhieuXuat_DTO(maxuat, ngayxuat, tonggtr);
                if (bLLPX.UpdatePhieuXuat(px) == true)
                {
                    dgvPX.DataSource = bLLPX.SelectPhieuXuat();
                    MessageBox.Show(" Bạn đã sửa thành công phiếu xuất " + txtMaXuat.Text, " Thông báo");
                    txtMaXuat.Text = " ";
                    txtTongGT.Text = " ";
                }
                else
                {
                    MessageBox.Show("Sửa thất bại, bạn không được sửa Mã xuất ", "THÔNG BÁO LỖI!");
                    txtMaXuat.Focus();
                }

            }

        }
        //Xóa PX
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maxuat = txtMaXuat.Text;
                DateTime ngayxuat = dtpNgayXuat.Value;
                decimal tonggtr = decimal.Parse(txtTongGT.Text);
                PhieuXuat_DTO px = new PhieuXuat_DTO(maxuat, ngayxuat, tonggtr);
                PhieuXuat_BLL.DeletePhieuXuat(maxuat);
                MessageBox.Show(" Bạn đã xóa thành công phiếu xuất " + txtMaXuat.Text, " Thông báo");
                dgvPX.DataSource = bLLPX.SelectPhieuXuat();
                txtMaXuat.Text = " ";
                txtTongGT.Text = " ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(" Đã xảy ra lỗi. Vui lòng xóa chi tiết phiếu xuất " + txtMaXuat.Text, "Thông Báo Lỗi!");

            }
        }

        private void dgvPX_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvPX.CurrentRow.Index;
            txtMaXuat.Text = dgvPX.Rows[i].Cells[0].Value.ToString();
            dtpNgayXuat.Text = dgvPX.Rows[i].Cells[1].Value.ToString();
            txtTongGT.Text = dgvPX.Rows[i].Cells[2].Value.ToString();
        }
        //Tìm kiếm
        public void LoadGrid()
        {
            dgvPX.DataSource = bLLPX.SelectPhieuXuat();
        }
        public void LoadGrid1()
        {
            dgvCTPX.DataSource = bLLCTPX.SelectChiTietPX();
        }
        public void LoadGridByKeyWord()
        {
            try
            {
                dgvPX.DataSource = bLLPX.TimPhieuXuat(txtFind.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(" Không tồn tại mã xuất " + txtFind.Text);
            }
        }
        public void LoadGridByKeyWord1()
        {
            dgvCTPX.DataSource = bLLCTPX.TimChiTietPX(txtFind.Text);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            LoadGridByKeyWord();
            LoadGridByKeyWord1();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            txtFind.Text = " ";
            LoadGrid();
            LoadGrid1();
        }
        //Tạo CTPX
        private void TaoCTPX_Click(object sender, EventArgs e)
        {
            if (this.txtctMaXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã xuất ", " Thông Báo Lỗi!");
                txtctMaXuat.Focus();
            }
            else
             if (this.cboMaSP.Items == null)
            {
                MessageBox.Show(" Vui lòng điền mã sản phẩm ", " Thông Báo Lỗi!");
                cboMaSP.Focus();
            }
            else
             if (this.txtSLXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền số lượng xuất ", " Thông Báo Lỗi!");
                txtSLXuat.Focus();
            }
            else
            if (this.txtDonGiaXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền đơn giá xuất ", " Thông Báo Lỗi!");
                txtDonGiaXuat.Focus();
            }
            else
                try
                {
                    string maxuat = txtctMaXuat.Text;
                    string masp = cboMaSP.Text;
                    string ghichu = txtGhiChu.Text;
                    int soluongxuat = int.Parse(txtSLXuat.Text);
                    decimal dongiaxuat = decimal.Parse(txtDonGiaXuat.Text);
                    decimal tongxuat = dongiaxuat * soluongxuat;
                    ChiTietPhieuXuat_DTO ctpx = new ChiTietPhieuXuat_DTO(maxuat, masp, ghichu, soluongxuat, dongiaxuat, tongxuat);
                    ChiTietPhieuXuat_BLL.InsertChiTietPX(ctpx);
                    MessageBox.Show(" Bạn đã tạo thành công chi tiết phiếu xuất " + txtctMaXuat.Text, "Thông Báo ");
                    dgvCTPX.DataSource = bLLCTPX.SelectChiTietPX();
                    txtctMaXuat.Text = " ";
                    cboMaSP.Text = " ";
                    txtGhiChu.Text = " ";
                    txtSLXuat.Text = " ";
                    txtDonGiaXuat.Text = " ";
                    txtTongXuat.Text = " ";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Không tồn tại mã xuất " + txtctMaXuat.Text + "Vui lòng nhập lại mã xuất", "Thông Báo Lỗi!");
                }
        }
        //Sửa CTPX
        private void btnUpCTPX_Click(object sender, EventArgs e)
        {
            if (this.txtctMaXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã xuất ", " Thông Báo Lỗi!");
                txtctMaXuat.Focus();
            }
            else
             if (this.cboMaSP.Items == null)
            {
                MessageBox.Show(" Vui lòng điền mã sản phẩm ", " Thông Báo Lỗi!");
                cboMaSP.Focus();
            }
            else
             if (this.txtSLXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền số lượng xuất ", " Thông Báo Lỗi!");
                txtSLXuat.Focus();
            }
            else
            if (this.txtDonGiaXuat.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền đơn giá xuất ", " Thông Báo Lỗi!");
                txtDonGiaXuat.Focus();
            }
            else

            {
                string maxuat = txtctMaXuat.Text;
                string masp = cboMaSP.Text;
                string ghichu = txtGhiChu.Text;
                int soluongxuat = int.Parse(txtSLXuat.Text);
                decimal dongiaxuat = decimal.Parse(txtDonGiaXuat.Text);
                decimal tongxuat = dongiaxuat * soluongxuat;
                ChiTietPhieuXuat_DTO ctpx = new ChiTietPhieuXuat_DTO(maxuat, masp, ghichu, soluongxuat, dongiaxuat, tongxuat);
                if (bLLCTPX.UpdateChiTietPX(ctpx) == true)
                {
                    MessageBox.Show("Bạn đã sửa thành công chi tiết phiếu xuất " + txtctMaXuat.Text, "Thông Báo");
                    dgvCTPX.DataSource = bLLCTPX.SelectChiTietPX();
                    txtctMaXuat.Text = " ";
                    cboMaSP.Text = " ";
                    txtGhiChu.Text = " ";
                    txtSLXuat.Text = " ";
                    txtDonGiaXuat.Text = " ";
                    txtTongXuat.Text = " ";
                }
                else
                {
                    MessageBox.Show("Sửa thất bại, bạn không được sửa Mã xuất ", "THÔNG BÁO LỖI!");
                }
            }

        }
        //Xóa CTPX
        private void btnXoaCTPX_Click(object sender, EventArgs e)
        {

            string maxuat = txtctMaXuat.Text;
            string masp = cboMaSP.Text;
            string ghichu = txtGhiChu.Text;
            int soluongxuat = int.Parse(txtSLXuat.Text);
            decimal dongiaxuat = decimal.Parse(txtDonGiaXuat.Text);
            decimal tongxuat = decimal.Parse(txtTongXuat.Text);
            ChiTietPhieuXuat_DTO ctpx = new ChiTietPhieuXuat_DTO(maxuat, masp, ghichu, soluongxuat, dongiaxuat, tongxuat);
            ChiTietPhieuXuat_BLL.DeleteChiTietPX(maxuat);
            MessageBox.Show(" Bạn đã xóa thành công chi tiết phiếu xuất " + txtctMaXuat.Text, "Thông Báo");
            dgvCTPX.DataSource = bLLCTPX.SelectChiTietPX();
            txtctMaXuat.Text = " ";
            cboMaSP.Text = " ";
            txtGhiChu.Text = " ";
            txtSLXuat.Text = " ";
            txtDonGiaXuat.Text = " ";
            txtTongXuat.Text = " ";
        }
        // Rành buộc chỉ được nhập số
        private void txtTongGT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaXuat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSLXuat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnRe1_Click(object sender, EventArgs e)
        {
            txtctMaXuat.Text = " ";
            cboMaSP.Text = " ";
            txtGhiChu.Text = " ";
            txtSLXuat.Text = " ";
            txtDonGiaXuat.Text = " ";
            txtTongXuat.Text = " ";
            txtMaXuat.Text = " ";
            txtTongGT.Text = " ";
        }
        Bitmap bitmap;
        //In PX
        private void btnIn_Click(object sender, EventArgs e)
        {
            int height = dgvPX.Height;
            dgvPX.Height = dgvPX.Rows.Count * dgvPX.RowTemplate.Height * 2;
            bitmap = new Bitmap(dgvPX.Width, dgvPX.Height);
            dgvPX.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvPX.Width, dgvPX.Height));
            printPreviewDialog1.PrintPreviewControl.Zoom = 1;
            printPreviewDialog1.ShowDialog();
            dgvPX.Height = height;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bitmap, 0, 0);
        }
        //In CTPX
        private void btnInCTPX_Click(object sender, EventArgs e)
        {
            int height = dgvCTPX.Height;
            dgvCTPX.Height = dgvCTPX.Rows.Count * dgvCTPX.RowTemplate.Height * 2;
            bitmap = new Bitmap(dgvCTPX.Width, dgvCTPX.Height);
            dgvCTPX.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvCTPX.Width, dgvCTPX.Height));
            printPreviewDialog1.PrintPreviewControl.Zoom = 1;
            printPreviewDialog1.ShowDialog();
            dgvCTPX.Height = height;
        }

        private void dgvCTPX_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvCTPX.CurrentRow.Index;
            txtctMaXuat.Text = dgvCTPX.Rows[i].Cells[0].Value.ToString();
            cboMaSP.Text = dgvCTPX.Rows[i].Cells[1].Value.ToString();
            txtGhiChu.Text = dgvCTPX.Rows[i].Cells[2].Value.ToString();
            txtSLXuat.Text = dgvCTPX.Rows[i].Cells[3].Value.ToString();
            txtDonGiaXuat.Text = dgvCTPX.Rows[i].Cells[4].Value.ToString();
            txtTongXuat.Text = dgvCTPX.Rows[i].Cells[5].Value.ToString();
        }
        // Rành buộc
        private void txtMaXuat_TextChanged(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            txtMaXuat.Focus();
            if (control.Text.Length > 5)
            {
                MessageBox.Show(" Mã xuất không được quá 5 ký tự. Vui lòng nhập lại! ", " Thông Báo Lỗi!");
                txtMaXuat.Text = " ";
            }
        }

        private void txtctMaXuat_TextChanged(object sender, EventArgs e)
        {
            txtctMaXuat.Focus();
            Control control = (Control)sender;
            if (control.Text.Length >= 6)
            {
                MessageBox.Show(" Mã xuất không được quá 5 ký tự. Vui lòng nhập lại! ", " Thông Báo Lỗi!");
                txtctMaXuat.Text = " ";
            }
        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            txtFind.Focus();
            Control control = (Control)sender;

            if (control.Text.Length >= 6)
            {
                MessageBox.Show(" Mã xuất không được quá 5 ký tự. Vui lòng nhập lại! ", " Thông Báo Lỗi!");
                txtFind.Text = " ";
            }
        }
    }
}
